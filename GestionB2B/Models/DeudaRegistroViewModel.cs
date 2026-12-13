using System.ComponentModel.DataAnnotations;

namespace GestionB2B.Models
{
    public class DeudaRegistroViewModel
    {
        [Range(1, int.MaxValue,
            ErrorMessage = "Debe seleccionar una operación.")]
        [Display(Name = "Operación aduanera")]
        public int IdOperacion { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Debe seleccionar un concepto de cobro.")]
        [Display(Name = "Concepto de cobro")]
        public int IdConcepto { get; set; }

        public bool ConfirmarDuplicado { get; set; }
    }
}
