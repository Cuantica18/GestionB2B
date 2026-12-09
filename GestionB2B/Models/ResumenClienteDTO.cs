namespace GestionB2B.Models
{
    public class ResumenClienteDTO
    {
        public int IdCliente { get; set; }
        public string RUC { get; set; } = string.Empty;
        public string RazonSocial { get; set; } = string.Empty;
        public int TotalOperaciones { get; set; }
        public int CantidadDeudasPendientes { get; set; }
        public decimal MontoTotalPendiente { get; set; }
        public decimal MontoTotalPagado { get; set; }
    }
}