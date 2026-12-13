using GestionB2B.Models;
using GestionB2B.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using GestionB2B.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace GestionB2B.Controllers
{
    public class PagosController : Controller
    {
        private readonly IGestionB2BService _service;
        private readonly IHubContext<NotificacionesHub> _hub;

        public PagosController(
            IGestionB2BService service,
            IHubContext<NotificacionesHub> hub)
        {
            _service = service;
            _hub = hub;
        }

        // Cargar únicamente deudas pendientes
        private async Task CargarDeudasAsync()
        {
            var deudas = await _service.ListarDeudasAsync();

            ViewBag.Deudas = deudas
                .Where(d => d.Estado == "Pendiente")
                .ToList();
        }

        // RF07: Mostrar formulario de pago
        [HttpGet]
        public async Task<IActionResult> Liquidar()
        {
            await CargarDeudasAsync();

            return View(new PagoRegistroViewModel());
        }

        // RF07: Registrar pago íntegro
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Liquidar(
            PagoRegistroViewModel modelo)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var resultado =
                        await _service.LiquidarDeudasAsync(
                            modelo.IdsDeudas,
                            modelo.MetodoPago,
                            modelo.NumeroOperacion,
                            modelo.Observacion);

                    TempData["Mensaje"] =
                        $"Pago N.º {resultado.IdPago} registrado correctamente. " +
                        $"Total cobrado: S/ {resultado.TotalCobrado:N2}";

                    await _hub.Clients.All.SendAsync(
                    "RecibirNotificacion",
                     "Se ha registrado un nuevo pago.");

                    return RedirectToAction("Index", "Deudas");
                }
                catch (SqlException ex) when (ex.Number == 50000)
                {
                    ModelState.AddModelError("",
                        "Una o más deudas ya fueron pagadas o no son válidas.");
                }
            }

            await CargarDeudasAsync();

            return View(modelo);
        }
    }
}