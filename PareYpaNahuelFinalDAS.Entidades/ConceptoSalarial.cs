namespace PareYpaNahuelFinalDAS.Entidades
{
    public class ConceptoSalarial
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public TipoConcepto Tipo { get; set; } = TipoConcepto.Adicional;
        public TipoCalculoConcepto TipoCalculo { get; set; } = TipoCalculoConcepto.MontoFijo;
        public decimal Valor { get; set; }
        public bool AplicaATodos { get; set; }
        public bool Activo { get; set; } = true;

        public string TipoDescripcion => Tipo == TipoConcepto.Adicional ? "Adicional" : "Deducción";
        public string CalculoDescripcion => TipoCalculo == TipoCalculoConcepto.MontoFijo
            ? $"${Valor:N2}"
            : $"{Valor:N2}%";
    }
}
