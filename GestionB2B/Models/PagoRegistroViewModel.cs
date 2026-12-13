using System.ComponentModel.DataAnnotations;

namespace GestionB2B.Models
{
    public class PagoRegistroViewModel
    {
        [MinLength(1, ErrorMessage = "Seleccione al menos una deuda.")]
        public List<int> IdsDeudas { get; set; } = new();

        [Required(ErrorMessage = "Seleccione un método de pago.")]
        [StringLength(50)]
        public string MetodoPago { get; set; } = string.Empty;

        [StringLength(50)]
        public string? NumeroOperacion { get; set; }

        [StringLength(200)]
        public string? Observacion { get; set; }
    }
}