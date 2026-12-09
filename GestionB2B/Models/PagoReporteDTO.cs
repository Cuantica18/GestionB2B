namespace GestionB2B.Models
{
    public class PagoReporteDTO
    {
        public int IdPago { get; set; }
        public DateTime FechaPago { get; set; }
        public string MetodoPago { get; set; } = string.Empty;
        public string? NumeroOperacion { get; set; }
        public decimal MontoTotal { get; set; }
        public string? Observacion { get; set; }
    }
}