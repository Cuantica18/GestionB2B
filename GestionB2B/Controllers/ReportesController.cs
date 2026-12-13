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
    }
}