using System.ComponentModel.DataAnnotations;

namespace GestionB2B.Models
{
    public class Operacion
    {
        public int IdOperacion { get; set; }

        [StringLength(15)]
        [Display(Name = "Código de operación")]
        public string CodigoOperacion { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripción es obligatoria.")]
        [StringLength(200, ErrorMessage = "La descripción no puede superar los 200 caracteres.")]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; } = string.Empty;

        [Display(Name = "Cliente propietario")]
        public int? IdCliente { get; set; }

        [Display(Name = "Razón social")]
        public string? RazonSocialCliente { get; set; }

        [Display(Name = "Fecha de apertura")]
        public DateTime FechaApertura { get; set; }

        [StringLength(20)]
        public string Estado { get; set; } = "Activa";
    }
}