using PareYpaNahuelFinalDAS.Datos;
using PareYpaNahuelFinalDAS.Entidades;

namespace PareYpaNahuelFinalDAS.Negocio
{
    public class EmpleadoService
    {
        private readonly EmpleadoDao _empleadoDao = new();
        private readonly AreaDao _areaDao = new();
        private readonly RolDao _rolDao = new();

        public List<Empleado> ObtenerTodos(string? filtro = null, int? areaId = null, bool soloActivos = false)
            => _empleadoDao.ObtenerTodos(filtro, areaId, soloActivos);

        public Empleado? ObtenerPorId(int id) => _empleadoDao.ObtenerPorId(id);

        public void Guardar(Empleado emp)
        {
            if (emp == null) throw new ArgumentNullException(nameof(emp));

            if (string.IsNullOrWhiteSpace(emp.Legajo))
                throw new ValidationException("El legajo del empleado es obligatorio.");
            if (string.IsNullOrWhiteSpace(emp.Nombre))
                throw new ValidationException("El nombre del empleado es obligatorio.");
            if (string.IsNullOrWhiteSpace(emp.Apellido))
                throw new ValidationException("El apellido del empleado es obligatorio.");
            if (string.IsNullOrWhiteSpace(emp.Documento))
                throw new ValidationException("El documento (DNI/CUIT) del empleado es obligatorio.");

            if (emp.AreaId <= 0)
                throw new ValidationException("Debe seleccionar un área para el empleado.");
            if (emp.RolId <= 0)
                throw new ValidationException("Debe seleccionar un rol para el empleado.");

            var area = _areaDao.ObtenerPorId(emp.AreaId)
                ?? throw new ValidationException("El área seleccionada no existe.");
            if (!area.Activo)
                throw new ValidationException($"El área '{area.Nombre}' se encuentra inactiva.");

            var rol = _rolDao.ObtenerPorId(emp.RolId)
                ?? throw new ValidationException("El rol seleccionado no existe.");
            if (!rol.Activo)
                throw new ValidationException($"El rol '{rol.Nombre}' se encuentra inactivo.");

            // Regla clave: el rol debe pertenecer al área del empleado
            if (rol.AreaId != emp.AreaId)
                throw new ValidationException($"El rol '{rol.Nombre}' pertenece al área '{rol.AreaNombre}' y no corresponde al área '{area.Nombre}'.");

            string legajo = emp.Legajo.Trim();
            string documento = emp.Documento.Trim();
            int? excluirId = emp.Id > 0 ? emp.Id : null;

            if (_empleadoDao.ExisteLegajo(legajo, excluirId))
                throw new ValidationException($"Ya existe un empleado con el legajo '{legajo}'.");

            if (_empleadoDao.ExisteDocumento(documento, excluirId))
                throw new ValidationException($"Ya existe un empleado con el documento '{documento}'.");

            emp.Legajo = legajo;
            emp.Nombre = emp.Nombre.Trim();
            emp.Apellido = emp.Apellido.Trim();
            emp.Documento = documento;
            emp.Email = (emp.Email ?? string.Empty).Trim();
            // El sueldo base siempre proviene del rol asignado
            emp.SueldoBase = rol.SueldoBase;

            if (emp.Id == 0)
                _empleadoDao.Insertar(emp);
            else
                _empleadoDao.Actualizar(emp);
        }

        public void DarDeBajaOEliminar(int empleadoId)
        {
            var emp = _empleadoDao.ObtenerPorId(empleadoId)
                ?? throw new ValidationException("El empleado seleccionado no existe.");

            if (_empleadoDao.TieneMovimientosAsociados(empleadoId))
            {
                emp.Activo = false;
                _empleadoDao.Actualizar(emp);
                throw new ValidationException(
                    $"El empleado [{emp.Legajo}] {emp.NombreCompleto} posee registros de asistencia o liquidaciones asociadas, por lo que fue dado de baja lógica (inactivo).");
            }

            _empleadoDao.Eliminar(empleadoId);
        }
    }
}
