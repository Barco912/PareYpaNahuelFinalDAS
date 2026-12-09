namespace PareYpaNahuelFinalDAS.Entidades
{
    public class Empleado
    {
        public int Id { get; set; }
        public string Legajo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string Documento { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime FechaIngreso { get; set; } = DateTime.Today;
        public int AreaId { get; set; }
        public string AreaNombre { get; set; } = string.Empty;
        public int RolId { get; set; }
        public string RolNombre { get; set; } = string.Empty;

        public decimal SueldoBase { get; set; }
        public bool Activo { get; set; } = true;

        public string NombreCompleto => $"{Apellido}, {Nombre}".Trim(' ', ',');
        public string EtiquetaCombo => $"[{Legajo}] {NombreCompleto} - {AreaNombre} / {RolNombre}";

        public override string ToString() => EtiquetaCombo;
    }
}
