using System.ComponentModel.DataAnnotations;

namespace GestionB2B.Models
{
    public class Operacion
    {
        public int IdOperacion { get; set; }
        public string CodigoOperacion { get; set; } = string.Empty;

        [Required]
        public string Descripcion { get; set; } = string.Empty;

        public int? IdCliente { get; set; }
        public string? RazonSocialCliente { get; set; }
        public DateTime FechaApertura { get; set; }
        public string Estado { get; set; } = "Activa";
    }
}