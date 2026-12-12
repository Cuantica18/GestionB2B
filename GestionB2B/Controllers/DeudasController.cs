using GestionB2B.Models;
using GestionB2B.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;

namespace GestionB2B.Controllers
{
    public class DeudasController : Controller
    {
        private readonly IGestionB2BService _service;

        public DeudasController(IGestionB2BService service)
        {
            _service = service;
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

    }
}
