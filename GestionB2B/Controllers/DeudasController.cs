using GestionB2B.Models;
using GestionB2B.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using GestionB2B.Hubs;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace GestionB2B.Controllers
{
    public class DeudasController : Controller
    {
        private readonly IGestionB2BService _service;
        private readonly IHubContext<NotificacionesHub> _hub;
        private readonly ILogger<DeudasController> _logger;

        public DeudasController(
            IGestionB2BService service,
            IHubContext<NotificacionesHub> hub,
            ILogger<DeudasController> logger)
        {
            _service = service;
            _hub = hub;
            _logger = logger;
        }
        // Listado de deudas registradas
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var deudas = await _service.ListarDeudasAsync();

            return View(deudas);
        }

        private async Task CargarListasAsync()
        {
            var operaciones = await _service.ListarOperacionesAsync();

            ViewBag.Operaciones = operaciones
                .Where(o => o.Estado == "Activa")
                .Select(o => new SelectListItem
                {
                    Value = o.IdOperacion.ToString(),
                    Text = $"{o.CodigoOperacion} - {o.RazonSocialCliente}"
                })
                .ToList();

            var conceptos = await _service.ListarConceptosAsync();

            ViewBag.Conceptos = conceptos
                .Where(c => c.Activo && !c.EsMensual)
                .Select(c => new SelectListItem
                {
                    Value = c.IdConcepto.ToString(),
                    Text = $"{c.Nombre} - S/ {c.MontoBase:N2}"
                })
                .ToList();
        }
        // RF04: Mostrar formulario de registro
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await CargarListasAsync();

            return View(new DeudaRegistroViewModel());
        }

        // RF04: Registrar deuda individual
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            DeudaRegistroViewModel modelo)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    bool registrada =
                        await _service.RegistrarDeudaPuntualAsync(
                            modelo.IdOperacion,
                            modelo.IdConcepto,
                            modelo.ConfirmarDuplicado);

                    if (registrada)
                    {
                        TempData["Mensaje"] =
                            "Deuda registrada correctamente.";

                        return RedirectToAction(nameof(Index));
                    }

                    ModelState.AddModelError("",
                        "No se pudo registrar la deuda.");
                }
                catch (SqlException ex) when (ex.Number == 50010)
                {
                    ModelState.AddModelError("IdOperacion",
                        "La operación no existe o está cerrada.");
                }
                catch (SqlException ex) when (ex.Number == 50011)
                {
                    ModelState.AddModelError("IdConcepto",
                        "El concepto no es válido para un cobro puntual.");
                }
                catch (SqlException ex) when (ex.Number == 50012)
                {
                    ViewBag.RequiereConfirmacion = true;
                }
            }

            await CargarListasAsync();

            return View(modelo);
        }
        // RF05: Mostrar formulario de cargos masivos
        [HttpGet]
        public async Task<IActionResult> CargosMasivos()
        {
            await CargarConceptosMensuales();
            return View();
        }

        // RF05: Generar cargos masivos
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CargosMasivos(
            int idConcepto, string periodo)
        {
            if (idConcepto <= 0 || string.IsNullOrWhiteSpace(periodo))
            {
                ViewBag.Error = "Debe seleccionar un concepto y un periodo de facturación.";

                await CargarConceptosMensuales();
                return View();
            }

            try
            {
                int totalGeneradas = await _service
                    .GenerarCargosMasivosAsync(idConcepto, periodo);

                if (totalGeneradas > 0)
                {
                    ViewBag.Exito =
                        $"Proceso completado: se generaron {totalGeneradas} deuda(s) para el periodo {periodo}.";

                    // RF13: Notificación en tiempo real
                    try
                    {
                        await _hub.Clients.All.SendAsync(
                            "RecibirNotificacion",
                            $"Se han generado {totalGeneradas} cargos masivos para el periodo {periodo}.");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex,
                            "Los cargos se generaron, pero no se pudo enviar la notificación.");
                    }
                }
                else
                {
                    ViewBag.Aviso =
                        "No se generaron deudas nuevas. Las operaciones activas ya tienen este cargo o no existen operaciones activas.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al generar cargos masivos.");

                ViewBag.Error =
                    "Ocurrió un error al generar los cargos masivos.";
            }

            await CargarConceptosMensuales();
            return View();
        }

        private async Task CargarConceptosMensuales()
        {
            var conceptos = await _service.ListarConceptosAsync();

            ViewBag.Conceptos = conceptos
                .Where(c => c.Activo && c.EsMensual)
                .Select(c => new SelectListItem
                {
                    Value = c.IdConcepto.ToString(),
                    Text = $"{c.Nombre} (S/ {c.MontoBase:N2})"
                })
                .ToList();
        }
    }
}
