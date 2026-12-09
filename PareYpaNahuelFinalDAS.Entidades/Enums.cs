namespace PareYpaNahuelFinalDAS.Entidades
{
    public enum TipoConcepto : byte
    {
        Adicional = 1,
        Deduccion = 2
    }

    public enum TipoCalculoConcepto : byte
    {
        MontoFijo = 1,
        Porcentaje = 2
    }

    public enum CategoriaDetalleLiquidacion
    {
        SueldoBase,
        Adicional,
        HoraExtra50,
        HoraExtra100,
        Deduccion,
        DescuentoDemora
    }
}
