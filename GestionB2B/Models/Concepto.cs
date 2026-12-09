using System.ComponentModel.DataAnnotations;

namespace GestionB2B.Models
{
    public class Concepto
    {
        public int IdConcepto { get; set; }

        [Required]
        public string Nombre { get; set; } = string.Empty;

        [Range(0.01, 999999.99)]
        public decimal MontoBase { get; set; }

        public bool EsMensual { get; set; }
        public bool Activo { get; set; } = true;
    }
}