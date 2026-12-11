using System.ComponentModel.DataAnnotations;

namespace GestionB2B.Models
{
    public class OperacionRegistroViewModel
    {
        [Required(ErrorMessage = "La descripción es obligatoria.")]
        [StringLength(200, ErrorMessage = "La descripción no puede superar los 200 caracteres.")]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; } = string.Empty;

        [Display(Name = "Cliente propietario")]
        public int? IdCliente { get; set; }
    }
}