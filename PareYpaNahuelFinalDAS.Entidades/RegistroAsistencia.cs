namespace PareYpaNahuelFinalDAS.Entidades
{
    public class RegistroAsistencia
    {
        public int Id { get; set; }
        public int EmpleadoId { get; set; }
        public string Legajo { get; set; } = string.Empty;
        public string EmpleadoNombre { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public TimeSpan HoraEntrada { get; set; }
        public TimeSpan HoraSalida { get; set; }
        public string Observacion { get; set; } = string.Empty;
        public DateTime FechaImportacion { get; set; } = DateTime.Now;

        public string HoraEntradaTexto => HoraEntrada.ToString(@"hh\:mm");
        public string HoraSalidaTexto => HoraSalida.ToString(@"hh\:mm");
        public string DiaSemana => Fecha.ToString("dddd", new System.Globalization.CultureInfo("es-AR"));
    }
}
