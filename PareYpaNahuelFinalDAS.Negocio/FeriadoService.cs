using PareYpaNahuelFinalDAS.Datos;
using PareYpaNahuelFinalDAS.Entidades;

namespace PareYpaNahuelFinalDAS.Negocio
{
    public class FeriadoService
    {
        private readonly FeriadoDao _dao = new();

        public List<Feriado> ObtenerTodos(bool soloActivos = false) => _dao.ObtenerTodos(soloActivos);

        public void Guardar(Feriado feriado)
        {
            if (feriado == null) throw new ArgumentNullException(nameof(feriado));
            if (string.IsNullOrWhiteSpace(feriado.Descripcion))
                throw new ValidationException("La descripción del feriado es obligatoria.");

            int? excluirId = feriado.Id > 0 ? feriado.Id : null;
            if (_dao.ExisteFecha(feriado.Fecha.Date, excluirId))
                throw new ValidationException($"Ya existe un feriado cargado para la fecha {feriado.Fecha:dd/MM/yyyy}.");

            feriado.Fecha = feriado.Fecha.Date;
            feriado.Descripcion = feriado.Descripcion.Trim();

            if (feriado.Id == 0)
                _dao.Insertar(feriado);
            else
                _dao.Actualizar(feriado);
        }

        public void Eliminar(int id) => _dao.Eliminar(id);
    }
}
