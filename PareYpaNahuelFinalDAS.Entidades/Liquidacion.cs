namespace PareYpaNahuelFinalDAS.Entidades
{
    public class Liquidacion
    {
        public int Id { get; set; }
        public int EmpleadoId { get; set; }
        public string EmpleadoLegajo { get; set; } = string.Empty;
        public string EmpleadoNombre { get; set; } = string.Empty;
        public string EmpleadoDocumento { get; set; } = string.Empty;
        public string AreaNombre { get; set; } = string.Empty;
        public string RolNombre { get; set; } = string.Empty;

        public int Anio { get; set; }
        public int Mes { get; set; }
        public DateTime FechaLiquidacion { get; set; } = DateTime.Now;

        public decimal SueldoBase { get; set; }
        public decimal TotalAdicionales { get; set; }
        public decimal CantidadHorasExtras50 { get; set; }
        public decimal MontoHorasExtras50 { get; set; }
        public decimal CantidadHorasExtras100 { get; set; }
        public decimal MontoHorasExtras100 { get; set; }
        public decimal TotalHorasExtras { get; set; }
        public decimal TotalDeducciones { get; set; }
        public int CantidadDemoras { get; set; }
        public decimal DescuentoDemoras { get; set; }
        public decimal SueldoNeto { get; set; }

        public bool Anulada { get; set; }
        public string Observaciones { get; set; } = string.Empty;

        // Propiedades auxiliares para previsualización / UI
        public bool YaLiquidadoEnPeriodo { get; set; }
        public int DiasTrabajados { get; set; }
        public string PeriodoTexto => $"{Mes:00}/{Anio}";
        public string EstadoTexto => Anulada ? "Anulada" : (YaLiquidadoEnPeriodo && Id == 0 ? "Ya liquidado" : "Vigente");

        public List<LiquidacionDetalle> Detalles { get; set; } = new List<LiquidacionDetalle>();
    }
}
