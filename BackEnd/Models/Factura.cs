namespace FacturasAPI.Models
{
    public class Factura
    {
        public int Id { get; set; }
        public string Clave { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
    }
}
