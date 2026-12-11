using Microsoft.AspNetCore.Mvc;
using GestionB2B.Services;
using GestionB2B.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;


namespace GestionB2B.Controllers
{
    public class OperacionesController : Controller
    {
        private readonly IGestionB2BService _service;

        public OperacionesController(IGestionB2BService service)
        {
            _service = service;
        }

        // RF02: Listado de operaciones aduaneras
        public async Task<IActionResult> Index()
        {
            var operaciones = await _service.ListarOperacionesAsync();

            return View(operaciones);
        }

        // RF02: Mostrar formulario de registro
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var clientes = await _service.ListarClientesAsync();

            ViewBag.Clientes = new SelectList(
                clientes,
                "IdCliente",
                "RazonSocial"
            );

            return View(new OperacionRegistroViewModel());
        }

        // RF02: Registrar nueva operación
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            OperacionRegistroViewModel modelo)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    string codigo = await _service.RegistrarOperacionAsync(
                        modelo.Descripcion.Trim(),
                        modelo.IdCliente
                    );

                    if (!string.IsNullOrEmpty(codigo))
                    {
                        TempData["Mensaje"] =
                            $"Operación {codigo} registrada correctamente.";

                        return RedirectToAction(nameof(Index));
                    }

                    ModelState.AddModelError("",
                        "No se pudo registrar la operación.");
                }
                catch (SqlException ex) when (ex.Number == 50001)
                {
                    ModelState.AddModelError("Descripcion",
                        "La descripción es obligatoria.");
                }
                catch (SqlException ex) when (ex.Number == 50002)
                {
                    ModelState.AddModelError("IdCliente",
                        "El cliente no existe o está inactivo.");
                }
                catch (SqlException ex) when (ex.Number == 50003)
                {
                    ModelState.AddModelError("",
                        "Se alcanzó el límite de códigos de operación.");
                }
            }

            var clientes = await _service.ListarClientesAsync();

            ViewBag.Clientes = new SelectList(
                clientes,
                "IdCliente",
                "RazonSocial",
                modelo.IdCliente
            );

            return View(modelo);
        }

        // RF02: Mostrar confirmación de cierre
        [HttpGet]
        public async Task<IActionResult> Cerrar(int id)
        {
            var operaciones = await _service.ListarOperacionesAsync();

            var operacion = operaciones.FirstOrDefault(
                o => o.IdOperacion == id);

            if (operacion == null)
            {
                return NotFound();
            }

            if (operacion.Estado != "Activa")
            {
                return RedirectToAction(nameof(Index));
            }

            return View(operacion);
        }

        // RF02: Confirmar cierre de operación
        [HttpPost, ActionName("Cerrar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CerrarConfirmado(int id)
        {
            bool cerrada = await _service.CerrarOperacionAsync(id);

            if (cerrada)
            {
                TempData["Mensaje"] =
                    "Operación cerrada correctamente.";

                return RedirectToAction(nameof(Index));
            }

            var operaciones = await _service.ListarOperacionesAsync();

            var operacion = operaciones.FirstOrDefault(
                o => o.IdOperacion == id);

            if (operacion == null)
            {
                return NotFound();
            }

            ModelState.AddModelError("",
                "No se puede cerrar la operación. " +
                "Verifique que esté activa y no tenga deudas pendientes.");

            return View("Cerrar", operacion);
        }

    }
}