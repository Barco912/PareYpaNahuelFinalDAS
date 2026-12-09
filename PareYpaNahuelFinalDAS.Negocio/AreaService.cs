using PareYpaNahuelFinalDAS.Datos;
using PareYpaNahuelFinalDAS.Entidades;

namespace PareYpaNahuelFinalDAS.Negocio
{
    public class AreaService
    {
        private readonly AreaDao _areaDao = new();

        public List<Area> ObtenerTodas(bool soloActivas = false) => _areaDao.ObtenerTodas(soloActivas);

        public Area? ObtenerPorId(int id) => _areaDao.ObtenerPorId(id);

        public void Guardar(Area area)
        {
            if (area == null) throw new ArgumentNullException(nameof(area));
            if (string.IsNullOrWhiteSpace(area.Nombre))
                throw new ValidationException("El nombre del área es obligatorio.");

            string nombre = area.Nombre.Trim();
            if (nombre.Length > 100)
                throw new ValidationException("El nombre del área no puede superar los 100 caracteres.");

            int? excluirId = area.Id > 0 ? area.Id : null;
            if (_areaDao.ExisteNombre(nombre, excluirId))
                throw new ValidationException($"Ya existe un área registrada con el nombre '{nombre}'.");

            area.Nombre = nombre;
            area.Descripcion = (area.Descripcion ?? string.Empty).Trim();

            if (area.Id == 0)
                _areaDao.Insertar(area);
            else
                _areaDao.Actualizar(area);
        }

        public void Eliminar(int areaId)
        {
            var area = _areaDao.ObtenerPorId(areaId)
                ?? throw new ValidationException("El área seleccionada no existe.");

            if (_areaDao.TieneRolesOEmpleados(areaId))
            {
                // Baja lógica si tiene roles o empleados asociados
                area.Activo = false;
                _areaDao.Actualizar(area);
                throw new ValidationException(
                    $"El área '{area.Nombre}' tiene roles o empleados asociados, por lo que fue dada de baja lógica (inactiva) en lugar de eliminarse físicamente.");
            }

            _areaDao.Eliminar(areaId);
        }
    }
}
