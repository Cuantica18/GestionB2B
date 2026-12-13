using System.ComponentModel.DataAnnotations;

namespace GestionB2B.Models
{
    public class Cliente
    {
        public int IdCliente { get; set; }

        [Required(ErrorMessage = "El RUC es obligatorio.")]
        [StringLength(11, MinimumLength = 11,
            ErrorMessage = "El RUC debe tener 11 dígitos.")]
        [RegularExpression(@"^[0-9]{11}$",
            ErrorMessage = "El RUC debe contener solo números.")]
        public string RUC { get; set; } = string.Empty;

        [Required(ErrorMessage = "La razón social es obligatoria.")]
        [StringLength(150)]
        public string RazonSocial { get; set; } = string.Empty;

        [Required(ErrorMessage = "El contacto es obligatorio.")]
        [StringLength(100)]
        public string Contacto { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "Ingrese un correo válido.")]
        [StringLength(100)]
        public string Correo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El teléfono es obligatorio.")]
        [StringLength(20)]
        public string Telefono { get; set; } = string.Empty;

        public bool Activo { get; set; } = true;
    }
}