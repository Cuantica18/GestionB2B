using System.ComponentModel.DataAnnotations;

namespace GestionB2B.Models
{
    public class Concepto
    {
        public int IdConcepto { get; set; }

        [Required(ErrorMessage = "El nombre del concepto es obligatorio.")]
        [StringLength(120, ErrorMessage = "El nombre no puede superar los 120 caracteres.")]
        [Display(Name = "Concepto de cobro")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El monto base es obligatorio.")]
        [Range(typeof(decimal), "0.01", "99999999.99",
            ParseLimitsInInvariantCulture = true,
            ErrorMessage = "El monto debe estar entre 0.01 y 99999999.99 soles.")]
        [Display(Name = "Tarifa base (S/)")]
        public decimal MontoBase { get; set; }

        [Display(Name = "¿Es un cobro mensual?")]
        public bool EsMensual { get; set; } = false;

        [Display(Name = "Estado activo")]
        public bool Activo { get; set; } = true;
    }
}