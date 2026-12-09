using PareYpaNahuelFinalDAS.Datos;
using PareYpaNahuelFinalDAS.Entidades;

namespace PareYpaNahuelFinalDAS.Negocio
{
    public class ConceptoSalarialService
    {
        private readonly ConceptoSalarialDao _dao = new();

        public List<ConceptoSalarial> ObtenerTodos(bool soloActivos = false) => _dao.ObtenerTodos(soloActivos);

        public List<EmpleadoConcepto> ObtenerAsignacionesPorEmpleado(int empleadoId)
            => _dao.ObtenerAsignacionesPorEmpleado(empleadoId);

        public void Guardar(ConceptoSalarial concepto)
        {
            if (concepto == null) throw new ArgumentNullException(nameof(concepto));
            if (string.IsNullOrWhiteSpace(concepto.Codigo))
                throw new ValidationException("El código del concepto es obligatorio.");
            if (string.IsNullOrWhiteSpace(concepto.Nombre))
                throw new ValidationException("El nombre del concepto es obligatorio.");
            if (concepto.Valor <= 0)
                throw new ValidationException("El valor del concepto debe ser mayor a cero.");
            if (concepto.TipoCalculo == TipoCalculoConcepto.Porcentaje && concepto.Valor > 100)
                throw new ValidationException("Un porcentaje no puede superar el 100%.");

            string codigo = concepto.Codigo.Trim().ToUpperInvariant();
            int? excluirId = concepto.Id > 0 ? concepto.Id : null;
            if (_dao.ExisteCodigo(codigo, excluirId))
                throw new ValidationException($"Ya existe un concepto salarial con el código '{codigo}'.");

            concepto.Codigo = codigo;
            concepto.Nombre = concepto.Nombre.Trim();

            if (concepto.Id == 0)
                _dao.Insertar(concepto);
            else
                _dao.Actualizar(concepto);
        }

        public void Eliminar(int conceptoId)
        {
            var concepto = _dao.ObtenerPorId(conceptoId)
                ?? throw new ValidationException("El concepto salarial no existe.");

            if (_dao.EstaEnUsoEnLiquidaciones(conceptoId))
            {
                concepto.Activo = false;
                _dao.Actualizar(concepto);
                throw new ValidationException(
                    $"El concepto '{concepto.Nombre}' fue utilizado en liquidaciones históricas, por lo que fue desactivado en lugar de eliminarse.");
            }

            _dao.Eliminar(conceptoId);
        }

        public void GuardarAsignacionesEmpleado(int empleadoId, List<(int ConceptoId, decimal? ValorPersonalizado)> asignaciones)
        {
            if (empleadoId <= 0)
                throw new ValidationException("Empleado inválido.");

            foreach (var item in asignaciones)
            {
                if (item.ValorPersonalizado.HasValue && item.ValorPersonalizado.Value <= 0)
                    throw new ValidationException("El valor personalizado debe ser mayor a cero.");
            }

            _dao.GuardarAsignacionesEmpleado(empleadoId, asignaciones);
        }
    }
}
