using Aplicacion.DTOs.Pago;
using Aplicacion.UseCases.Pagos;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PagoController : ControllerBase
    {
        private readonly RegistrarPagoUseCase _registrar;
        private readonly ListarPagosUseCase _listar;
        private readonly VerHistorialPagosUseCase _historial;
        private readonly ConfirmarPagoUseCase _confirmar;

        public PagoController(
            RegistrarPagoUseCase registrar,
            ListarPagosUseCase listar,
            VerHistorialPagosUseCase historial,
            ConfirmarPagoUseCase confirmar)
        {
            _registrar = registrar;
            _listar = listar;
            _historial = historial;
            _confirmar = confirmar;
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar([FromBody] PagoCreateDTO dto)
        {
            try
            {
                var pago = await _registrar.Ejecutar(dto);
                return Ok(pago);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpGet("listar")]
        public async Task<IActionResult> Listar()
        {
            var pagos = await _listar.Ejecutar();
            return Ok(pagos);
        }

        [HttpGet("historial/{usuarioId}")]
        public async Task<IActionResult> Historial(Guid usuarioId)
        {
            var pagos = await _historial.Ejecutar(usuarioId);
            return Ok(pagos);
        }

        [HttpPut("confirmar/{id}")]
        public async Task<IActionResult> Confirmar(Guid id)
        {
            await _confirmar.Ejecutar(id);
            return Ok(new { mensaje = "Pago confirmado correctamente" });
        }
    }
}
