using GestionB2B.Models;
using GestionB2B.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace GestionB2B.Controllers
{
    public class ConceptosController : Controller
    {
        private readonly IGestionB2BService _service;

        public ConceptosController(IGestionB2BService service)
        {
            _service = service;
        }

        // RF03: Listar conceptos de cobro
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var conceptos = await _service.ListarConceptosAsync();

            return View(conceptos);
        }

        // RF03: Mostrar formulario de registro
        [HttpGet]
        public IActionResult Create()
        {
            return View(new Concepto());
        }

        // RF03: Registrar un nuevo concepto
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Nombre,MontoBase,EsMensual")] Concepto concepto)
        {
            ValidarFormatoMonto(concepto);

            if (ModelState.IsValid)
            {
                try
                {
                    bool registrado =
                        await _service.RegistrarConceptoAsync(concepto);

                    if (registrado)
                    {
                        TempData["Mensaje"] =
                            "Concepto de cobro registrado correctamente.";

                        return RedirectToAction(nameof(Index));
                    }

                    ModelState.AddModelError("",
                        "No se pudo registrar el concepto.");
                }
                catch (SqlException ex)
                    when (ex.Number == 2627 || ex.Number == 2601)
                {
                    ModelState.AddModelError("Nombre",
                        "Ya existe un concepto con ese nombre.");
                }
            }

            return View(concepto);
        }

        // RF03: Mostrar formulario de edición
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var concepto =
                await _service.ObtenerConceptoPorIdAsync(id);

            if (concepto == null)
            {
                return NotFound();
            }

            return View(concepto);
        }

        // RF03: Actualizar concepto de cobro
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("IdConcepto,Nombre,MontoBase,EsMensual")]
    Concepto concepto)
        {
            if (id != concepto.IdConcepto)
            {
                return BadRequest();
            }

            ValidarFormatoMonto(concepto);

            if (ModelState.IsValid)
            {
                try
                {
                    bool actualizado =
                        await _service.ActualizarConceptoAsync(concepto);

                    if (actualizado)
                    {
                        TempData["Mensaje"] =
                            "Concepto de cobro actualizado correctamente.";

                        return RedirectToAction(nameof(Index));
                    }

                    ModelState.AddModelError("",
                        "No se pudo actualizar el concepto. " +
                        "Verifique que exista y esté activo.");
                }
                catch (SqlException ex)
                    when (ex.Number == 2627 || ex.Number == 2601)
                {
                    ModelState.AddModelError("Nombre",
                        "Ya existe un concepto con ese nombre.");
                }
            }

            return View(concepto);
        }

        // RF03: Mostrar confirmación de desactivación
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var concepto =
                await _service.ObtenerConceptoPorIdAsync(id);

            if (concepto == null)
            {
                return NotFound();
            }

            return View(concepto);
        }
        // RF03: Confirmar desactivación del concepto
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmado(int id)
        {
            bool desactivado =
                await _service.DesactivarConceptoAsync(id);

            if (desactivado)
            {
                TempData["Mensaje"] =
                    "Concepto de cobro desactivado correctamente.";

                return RedirectToAction(nameof(Index));
            }

            var concepto =
                await _service.ObtenerConceptoPorIdAsync(id);

            if (concepto == null)
            {
                return NotFound();
            }

            ModelState.AddModelError("",
                "No se pudo desactivar el concepto.");

            return View("Delete", concepto);
        }

        private void ValidarFormatoMonto(Concepto concepto)
        {
            if (!ModelState.TryGetValue("MontoBase", out var entrada))
            {
                ModelState.AddModelError("MontoBase",
                    "Debe ingresar una tarifa.");
                return;
            }

            string texto = entrada.AttemptedValue ?? "";

            if (!System.Text.RegularExpressions.Regex.IsMatch(
                texto, @"\A[0-9]+(,[0-9]{1,2})?\z"))
            {
                ModelState.AddModelError("MontoBase",
                    "Ingrese un monto válido utilizando la coma decimal.");
                return;
            }

            if (!decimal.TryParse(
                texto.Replace(',', '.'),
                System.Globalization.NumberStyles.AllowDecimalPoint,
                System.Globalization.CultureInfo.InvariantCulture,
                out decimal monto)
                || monto != concepto.MontoBase)
            {
                ModelState.AddModelError("MontoBase",
                    "No se pudo interpretar correctamente la tarifa.");
            }
        }

    }
}
