namespace PareYpaNahuelFinalDAS.Entidades
{
    public class Feriado
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Today;
        public string Descripcion { get; set; } = string.Empty;
        public bool Activo { get; set; } = true;
    }
}
