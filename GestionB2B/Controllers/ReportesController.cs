using GestionB2B.Models;
using GestionB2B.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestionB2B.Controllers
{
    public class ReportesController : Controller
    {
        private readonly IGestionB2BService _service;

        public ReportesController(IGestionB2BService service)
        {
            _service = service;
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

        // RF10: Estado de cuenta por RUC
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

            var resultado = await _service.EstadoCuentaPorRucAsync(ruc);

            if (resultado.Resumen == null)
            {
                ModelState.AddModelError("",
                    "No se encontró un cliente con ese RUC.");

                return View(new List<Deuda>());
            }

            ViewBag.Resumen = resultado.Resumen;

            var operaciones = await _service.ListarOperacionesAsync();

            ViewBag.Operaciones = operaciones
                .Where(o => o.IdCliente == resultado.Resumen.IdCliente)
                .ToList();

            return View(resultado.Detalle);
        }

    }
}