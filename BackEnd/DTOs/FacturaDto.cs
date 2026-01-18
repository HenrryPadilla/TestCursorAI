using System.ComponentModel.DataAnnotations;

namespace FacturasAPI.DTOs
{
    public class FacturaDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "La clave es requerida")]
        [StringLength(50, ErrorMessage = "La clave no puede exceder 50 caracteres")]
        public string Clave { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre es requerido")]
        [StringLength(200, ErrorMessage = "El nombre no puede exceder 200 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha es requerida")]
        public DateTime Fecha { get; set; }
    }
}
