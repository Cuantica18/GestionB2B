using GestionB2B.Models;
using GestionB2B.Services;
using Microsoft.AspNetCore.Mvc;
using GestionB2B.Grpc;
using Grpc.Core;
using System.Globalization;

namespace GestionB2B.Controllers
{
    public class ReportesController : Controller
    {
        private readonly IGestionB2BService _service;
        private readonly ResumenClienteGrpc.ResumenClienteGrpcClient _grpc;

        public ReportesController(
            IGestionB2BService service,
            ResumenClienteGrpc.ResumenClienteGrpcClient grpc)
        {
            _service = service;
            _grpc = grpc;
        }

        // RF09: Reporte de caja por periodo
        [HttpGet]
        public async Task<IActionResult> Caja(
            DateTime? inicio, DateTime? fin)
        {
            DateTime fechaInicio = inicio ?? DateTime.Today;
            DateTime fechaFin = fin ?? DateTime.Today;

            ViewBag.Inicio = fechaInicio.ToString("yyyy-MM-dd");
            ViewBag.Fin = fechaFin.ToString("yyyy-MM-dd");

            if (fechaInicio.Date > fechaFin.Date)
            {
                ModelState.AddModelError("",
                    "La fecha inicial no puede ser mayor a la fecha final.");
            }

            if (!ModelState.IsValid)
            {
                return View(new List<PagoReporteDTO>());
            }

            var pagos = await _service.ReporteCajaAsync(
                fechaInicio, fechaFin);

            return View(pagos);
        }

        // RF10 y RF12: Estado de cuenta y consulta gRPC
        [HttpGet]
        public async Task<IActionResult> EstadoCuenta(string? ruc)
        {
            ViewBag.Ruc = ruc;
            ViewBag.Resumen = null;
            ViewBag.Operaciones = new List<Operacion>();

            if (string.IsNullOrWhiteSpace(ruc))
            {
                return View(new List<Deuda>());
            }

            ruc = ruc.Trim();

            if (!System.Text.RegularExpressions.Regex.IsMatch(
                ruc, @"\A[0-9]{11}\z"))
            {
                ModelState.AddModelError("",
                    "El RUC debe contener 11 dígitos.");

                return View(new List<Deuda>());
            }

            try
            {
                // Consultar resumen financiero mediante gRPC
                var respuesta = await _grpc.ConsultarResumenAsync(
                    new ResumenSolicitud { Ruc = ruc },
                    deadline: DateTime.UtcNow.AddSeconds(10));

                ViewBag.Resumen = new ResumenClienteDTO
                {
                    IdCliente = respuesta.IdCliente,
                    RUC = respuesta.Ruc,
                    RazonSocial = respuesta.RazonSocial,
                    TotalOperaciones = respuesta.TotalOperaciones,
                    CantidadDeudasPendientes =
                        respuesta.CantidadDeudasPendientes,
                    MontoTotalPendiente = decimal.Parse(
                        respuesta.MontoTotalPendiente,
                        CultureInfo.InvariantCulture),
                    MontoTotalPagado = decimal.Parse(
                        respuesta.MontoTotalPagado,
                        CultureInfo.InvariantCulture)
                };

                // Recuperar detalle de deudas y operaciones
                var resultado =
                    await _service.EstadoCuentaPorRucAsync(ruc);

                var operaciones =
                    await _service.ListarOperacionesAsync();

                ViewBag.Operaciones = operaciones
                    .Where(o => o.IdCliente == respuesta.IdCliente)
                    .ToList();

                return View(resultado.Detalle);
            }
            catch (RpcException ex)
            {
                ViewBag.Resumen = null;

                ModelState.AddModelError("",
                    ex.StatusCode == global::Grpc.Core.StatusCode.NotFound
                        ? "No se encontró un cliente con ese RUC."
                        : "No se pudo realizar la consulta mediante gRPC.");

                return View(new List<Deuda>());
            }
        }
    }
}