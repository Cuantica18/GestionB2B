    using GestionB2B.Models;
 

    namespace GestionB2B.Services
    {
        public interface IGestionB2BService
        {
            // RF01: Clientes Corporativos B2B
            Task<List<Cliente>> ListarClientesAsync();
            Task<bool> RegistrarClienteAsync(Cliente c);
            Task<bool> ActualizarClienteAsync(Cliente c);
            Task<Cliente?> ObtenerClientePorIdAsync(int id);
            Task<bool> DesactivarClienteAsync(int id);

            // RF02: Operaciones Correlativas (OP-001...)
            Task<List<Operacion>> ListarOperacionesAsync();
            Task<string> RegistrarOperacionAsync(string descripcion, int? idCliente);
            Task<bool> CerrarOperacionAsync(int id);

        // RF03: Tarifario Dinámico
            Task<List<Concepto>> ListarConceptosAsync();
            Task<bool> RegistrarConceptoAsync(Concepto c);
            Task<bool> ActualizarConceptoAsync(Concepto c);
            Task<Concepto?> ObtenerConceptoPorIdAsync(int id);

            Task<bool> DesactivarConceptoAsync(int id);

        // RF04 - RF08: Deudas Individuales, Masivas y Liquidación Total
        Task<List<Deuda>> ListarDeudasAsync();
        Task<bool> RegistrarDeudaPuntualAsync(int idOperacion,int idConcepto,bool confirmarDuplicado = false);
        Task<int> GenerarCargosMasivosAsync(int idConcepto, string periodo);
            Task<(int IdPago, decimal TotalCobrado)> LiquidarDeudasAsync(List<int> idsDeudas, string metodoPago, string? numOp, string? obs);

            // RF09 - RF12: Reportes de Caja, Estado de Cuenta por RUC y gRPC
            Task<List<PagoReporteDTO>> ReporteCajaAsync(DateTime inicio, DateTime fin);
            Task<(ResumenClienteDTO? Resumen, List<Deuda> Detalle)> EstadoCuentaPorRucAsync(string ruc);
        }
    }

