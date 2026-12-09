namespace PareYpaNahuelFinalDAS.Entidades
{
    public class FilaEmpleadoExcel
    {
        public int NumeroFila { get; set; }
        public string Legajo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string Documento { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string AreaNombre { get; set; } = string.Empty;
        public string RolNombre { get; set; } = string.Empty;

        public int? AreaIdResuelta { get; set; }
        public int? RolIdResuelto { get; set; }
        public bool EsValida { get; set; }
        public string Estado { get; set; } = string.Empty;
    }

    public class FilaAsistenciaExcel
    {
        public int NumeroFila { get; set; }
        public DateTime Fecha { get; set; }
        public string Legajo { get; set; } = string.Empty;
        public TimeSpan HoraEntrada { get; set; }
        public TimeSpan HoraSalida { get; set; }

        public int? EmpleadoIdResuelto { get; set; }
        public string EmpleadoNombre { get; set; } = string.Empty;
        public bool EsValida { get; set; }
        public string Estado { get; set; } = string.Empty;
    }

    public class ResultadoLecturaExcel
    {
        public string RutaArchivo { get; set; } = string.Empty;
        public string NombreHojaEmpleados { get; set; } = string.Empty;
        public string NombreHojaAsistencia { get; set; } = string.Empty;
        public List<FilaEmpleadoExcel> Empleados { get; set; } = new List<FilaEmpleadoExcel>();
        public List<FilaAsistenciaExcel> Asistencias { get; set; } = new List<FilaAsistenciaExcel>();
        public List<string> Advertencias { get; set; } = new List<string>();
    }

    public class ResultadoImportacionDb
    {
        public int EmpleadosInsertados { get; set; }
        public int EmpleadosActualizados { get; set; }
        public int AsistenciasInsertadas { get; set; }
        public int AsistenciasActualizadas { get; set; }
    }
}
