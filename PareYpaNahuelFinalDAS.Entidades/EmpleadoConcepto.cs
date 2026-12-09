namespace PareYpaNahuelFinalDAS.Entidades
{
    public class EmpleadoConcepto
    {
        public int Id { get; set; }
        public int EmpleadoId { get; set; }
        public int ConceptoId { get; set; }
        public string ConceptoCodigo { get; set; } = string.Empty;
        public string ConceptoNombre { get; set; } = string.Empty;
        public TipoConcepto Tipo { get; set; }
        public TipoCalculoConcepto TipoCalculo { get; set; }
        public decimal ValorConcepto { get; set; }
        public decimal? ValorPersonalizado { get; set; }
        public bool Activo { get; set; } = true;

        public decimal ValorEfectivo => ValorPersonalizado ?? ValorConcepto;
    }
}
