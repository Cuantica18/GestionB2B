using System.ComponentModel.DataAnnotations;

namespace GestionB2B.Models
{
    public class Cliente
    {
        public int IdCliente { get; set; }

        [Required, StringLength(11, MinimumLength = 11)]
        public string RUC { get; set; } = string.Empty;

        [Required]
        public string RazonSocial { get; set; } = string.Empty;

        [Required]
        public string Contacto { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Correo { get; set; } = string.Empty;

        [Required]
        public string Telefono { get; set; } = string.Empty;

        public bool Activo { get; set; } = true;
    }
}