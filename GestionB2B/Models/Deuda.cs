namespace GestionB2B.Models
{
    public class Deuda
    {
        public int IdDeuda { get; set; }
        public int IdOperacion { get; set; }
        public string? CodigoOperacion { get; set; }
        public string? RazonSocialCliente { get; set; }
        public int IdConcepto { get; set; }
        public string? NombreConcepto { get; set; }
        public string Periodo { get; set; } = "Puntual";
        public decimal Monto { get; set; }
        public DateTime FechaEmision { get; set; }
        public string Estado { get; set; } = "Pendiente";
        public string? DescripcionOperacion { get; set; }
        public DateTime? FechaPago { get; set; }
        public string? MetodoPago { get; set; }
    }
}