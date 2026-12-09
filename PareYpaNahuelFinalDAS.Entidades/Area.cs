namespace PareYpaNahuelFinalDAS.Entidades
{
    public class Area
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public bool Activo { get; set; } = true;

        public override string ToString() => Nombre;
    }
}
