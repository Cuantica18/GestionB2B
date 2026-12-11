
using GestionB2B.Models;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Mvc;
using GestionB2B.Services;

namespace GestionB2B.Controllers
{
    public class ClientesController : Controller
    {
        private readonly IGestionB2BService _service;
        public ClientesController(IGestionB2BService service)
        {
            _service = service;
        }
        public async Task<IActionResult> Index()
        {
            var clientes = await _service.ListarClientesAsync();

            return View(clientes);
        }

        // RF01
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        // RF01: Mostrar formulario de edición
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var cliente = await _service.ObtenerClientePorIdAsync(id);

            if (cliente == null)
            {
                return NotFound();
            }

            return View(cliente);
        }

        // RF01: Actualizar los datos del cliente
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("IdCliente,RUC,RazonSocial,Contacto,Correo,Telefono")]
            Cliente cliente)
        {
            if (id != cliente.IdCliente)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(cliente);
            }

            try
            {
                var existente = await _service.ObtenerClientePorIdAsync(id);

                if (existente == null)
                {
                    return NotFound();
                }

                bool actualizado =
                    await _service.ActualizarClienteAsync(cliente);

                if (actualizado)
                {
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError("",
                    "No se pudo actualizar el cliente.");
            }
            catch (SqlException ex) when (
                ex.Number == 2627 || ex.Number == 2601)
            {
                ModelState.AddModelError("RUC",
                    "El RUC ya se encuentra registrado.");
            }

            return View(cliente);
        }


        // RF01
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("RUC,RazonSocial,Contacto,Correo,Telefono")] Cliente cliente)
        {
            if (!ModelState.IsValid)
            {
                return View(cliente);
            }

            try
            {
                bool registrado = await _service.RegistrarClienteAsync(cliente);

                if (registrado)
                {
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError("", "No se pudo registrar el cliente.");
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                ModelState.AddModelError("RUC", "El RUC ya se encuentra registrado.");
            }

            return View(cliente);
        }

        // RF01: Mostrar confirmación de desactivación
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var cliente = await _service.ObtenerClientePorIdAsync(id);

            if (cliente == null)
            {
                return NotFound();
            }

            return View(cliente);
        }

        // RF01: Confirmar borrado lógico del cliente
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cliente = await _service.ObtenerClientePorIdAsync(id);

            if (cliente == null)
            {
                return NotFound();
            }

            bool desactivado = await _service.DesactivarClienteAsync(id);

            if (desactivado)
            {
                TempData["Mensaje"] = "Cliente desactivado correctamente.";

                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("",
                "No se pudo desactivar al cliente. Verifique que no tenga " +
                "deudas sin pagar ni operaciones sin finalizar.");

            return View("Delete", cliente);
        }
    }
}
