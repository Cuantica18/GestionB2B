using GestionB2B.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GestionB2B.Controllers
{
    public class DeudasController : Controller
    {
        private readonly IGestionB2BService _servicio;

        public DeudasController(IGestionB2BService servicio)
        {
            _servicio = servicio;
        }

        // GET: /Deudas/CargosMasivos
        [HttpGet]
        public async Task<IActionResult> CargosMasivos()
        {
            await CargarConceptosMensuales();
            return View();
        }

        // POST: /Deudas/CargosMasivos
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CargosMasivos(int idConcepto, string periodo)
        {
            if (idConcepto <= 0 || string.IsNullOrWhiteSpace(periodo))
            {
                ViewBag.Error = "Debe seleccionar un concepto y un periodo de facturación.";
                await CargarConceptosMensuales();
                return View();
            }

            try
            {
                int totalGeneradas = await _servicio.GenerarCargosMasivosAsync(idConcepto, periodo);

                if (totalGeneradas > 0)
                {
                    ViewBag.Exito = $"Proceso completado: se generaron {totalGeneradas} deuda(s) para el periodo {periodo}.";
                }
                else
                {
                    ViewBag.Aviso = $"No se generaron deudas nuevas. Todas las operaciones activas ya tenían este cargo en el periodo {periodo} (o no hay operaciones activas).";
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Ocurrió un error al generar los cargos masivos: " + ex.Message;
            }

            await CargarConceptosMensuales();
            return View();
        }

        private async Task CargarConceptosMensuales()
        {
            var conceptos = await _servicio.ListarConceptosAsync();
            // Filtramos solo los conceptos marcados como mensuales (EsMensual == true)
            var mensuales = conceptos.Where(c => c.EsMensual).ToList();

            ViewBag.Conceptos = mensuales.Select(c => new SelectListItem
            {
                Value = c.IdConcepto.ToString(),
                Text = $"{c.Nombre} (S/ {c.MontoBase:N2})"
            }).ToList();
        }
    }
}