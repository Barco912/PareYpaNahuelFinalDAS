using PareYpaNahuelFinalDAS.Datos;
using PareYpaNahuelFinalDAS.Entidades;

namespace PareYpaNahuelFinalDAS.Negocio
{
    public class RolService
    {
        private readonly RolDao _rolDao = new();
        private readonly AreaDao _areaDao = new();

        public List<Rol> ObtenerTodos(int? areaId = null, bool soloActivos = false)
            => _rolDao.ObtenerTodos(areaId, soloActivos);

        public Rol? ObtenerPorId(int id) => _rolDao.ObtenerPorId(id);

        public void Guardar(Rol rol)
        {
            if (rol == null) throw new ArgumentNullException(nameof(rol));
            if (rol.AreaId <= 0)
                throw new ValidationException("Debe seleccionar un área válida para el rol.");

            var area = _areaDao.ObtenerPorId(rol.AreaId);
            if (area == null)
                throw new ValidationException("El área seleccionada no existe.");

            if (string.IsNullOrWhiteSpace(rol.Nombre))
                throw new ValidationException("El nombre del rol es obligatorio.");

            if (rol.SueldoBase <= 0)
                throw new ValidationException("El sueldo base mensual del rol debe ser mayor a cero.");

            string nombre = rol.Nombre.Trim();
            int? excluirId = rol.Id > 0 ? rol.Id : null;
            if (_rolDao.ExisteNombreEnArea(rol.AreaId, nombre, excluirId))
                throw new ValidationException($"Ya existe el rol '{nombre}' dentro del área '{area.Nombre}'.");

            // Si se cambia el área de un rol que ya tiene empleados, validar consistencia
            if (rol.Id > 0)
            {
                var actual = _rolDao.ObtenerPorId(rol.Id)
                    ?? throw new ValidationException("El rol a modificar no existe.");

                if (actual.AreaId != rol.AreaId && _rolDao.TieneEmpleadosAsociados(rol.Id))
                {
                    throw new ValidationException(
                        "No se puede cambiar el área de este rol porque ya tiene empleados asignados. " +
                        "Un rol pertenece a una única área.");
                }
            }

            rol.Nombre = nombre;
            if (rol.Id == 0)
                _rolDao.Insertar(rol);
            else
                _rolDao.Actualizar(rol);
        }

        public void Eliminar(int rolId)
        {
            var rol = _rolDao.ObtenerPorId(rolId)
                ?? throw new ValidationException("El rol seleccionado no existe.");

            if (_rolDao.TieneEmpleadosAsociados(rolId))
            {
                rol.Activo = false;
                _rolDao.Actualizar(rol);
                throw new ValidationException(
                    $"El rol '{rol.Nombre}' tiene empleados asociados, por lo que fue dado de baja lógica (inactivo).");
            }

            _rolDao.Eliminar(rolId);
        }
    }
}
