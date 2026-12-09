namespace PareYpaNahuelFinalDAS.Entidades
{
    public class LiquidacionDetalle
    {
        public int Id { get; set; }
        public int LiquidacionId { get; set; }
        public string Categoria { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public int? ConceptoId { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public decimal Cantidad { get; set; }
        public decimal ValorUnitario { get; set; }
        public decimal Importe { get; set; }
    }
}
