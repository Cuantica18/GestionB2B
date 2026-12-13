using GestionB2B.Services;
using Microsoft.AspNetCore.Mvc;
using GestionB2B.Models;
using Microsoft.Data.SqlClient;
using System.ComponentModel.DataAnnotations;

namespace GestionB2B.Controllers
{
    [ApiController]
    [Route("api")]
    public class GestionApiController : ControllerBase
    {
        private readonly IGestionB2BService _service;

        public GestionApiController(IGestionB2BService service)
        {
            _service = service;
        }

        // Consultar clientes
        [HttpGet("clientes")]
        public async Task<IActionResult> Clientes()
        {
            return Ok(await _service.ListarClientesAsync());
        }

        // Consultar operaciones
        [HttpGet("operaciones")]
        public async Task<IActionResult> Operaciones()
        {
            return Ok(await _service.ListarOperacionesAsync());
        }

        // Consultar deudas
        [HttpGet("deudas")]
        public async Task<IActionResult> Deudas()
        {
            return Ok(await _service.ListarDeudasAsync());
        }

        // Registrar cliente
        [HttpPost("clientes")]
        public async Task<IActionResult> RegistrarCliente(
            [FromBody] Cliente cliente)
        {
            if (!System.Text.RegularExpressions.Regex.IsMatch(
                cliente.RUC ?? "", @"\A[0-9]{11}\z"))
            {
                return BadRequest("El RUC debe contener 11 dígitos.");
            }

            try
            {
                bool registrado =
                    await _service.RegistrarClienteAsync(cliente);

                if (!registrado)
                    return BadRequest("No se pudo registrar el cliente.");

                return StatusCode(201, new
                {
                    mensaje = "Cliente registrado correctamente."
                });
            }
            catch (SqlException ex) when (
                ex.Number == 2601 || ex.Number == 2627)
            {
                return Conflict("El RUC ya está registrado.");
            }
        }

        // Registrar operación
        [HttpPost("operaciones")]
        public async Task<IActionResult> RegistrarOperacion(
            [FromBody] OperacionApiSolicitud modelo)
        {
            try
            {
                var codigo = await _service.RegistrarOperacionAsync(
                    modelo.Descripcion.Trim(),
                    modelo.IdCliente);

                if (string.IsNullOrWhiteSpace(codigo))
                    return BadRequest("No se pudo registrar la operación.");

                return StatusCode(201, new
                {
                    mensaje = "Operación registrada correctamente.",
                    codigoOperacion = codigo
                });
            }
            catch (SqlException ex) when (
                ex.Number >= 50000 && ex.Number <= 50999
                || ex.Number == 547)
            {
                return BadRequest("No se pudo registrar la operación. Verifique el cliente.");
            }
        }

        // Registrar deuda individual
        [HttpPost("deudas")]
        public async Task<IActionResult> RegistrarDeuda(
            [FromBody] DeudaRegistroViewModel modelo)
        {
            try
            {
                bool registrada =
                    await _service.RegistrarDeudaPuntualAsync(
                        modelo.IdOperacion,
                        modelo.IdConcepto,
                        modelo.ConfirmarDuplicado);

                if (!registrada)
                    return BadRequest("No se pudo registrar la deuda.");

                return StatusCode(201, new
                {
                    mensaje = "Deuda registrada correctamente."
                });
            }
            catch (SqlException ex) when (ex.Number == 50010)
            {
                return BadRequest("La operación no existe o está cerrada.");
            }
            catch (SqlException ex) when (ex.Number == 50011)
            {
                return BadRequest("El concepto no es válido.");
            }
            catch (SqlException ex) when (ex.Number == 50012)
            {
                return Conflict("El cobro repetido requiere confirmación.");
            }
        }

        public class OperacionApiSolicitud
        {
            [Required]
            [StringLength(200)]
            public string Descripcion { get; set; } = string.Empty;

            [Range(1, int.MaxValue)]
            public int? IdCliente { get; set; }
        }



    }
}