using Aplicacion.DTOs.Socio;
using Aplicacion.UseCases.Socios;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SocioController : ControllerBase
    {
        private readonly RegistrarSocioUseCase _registrarSocio;
        private readonly ActualizarSocioUseCase _actualizarSocio;
        private readonly EliminarSocioUseCase _eliminarSocio;
        private readonly ListarSociosUseCase _listarSocios;
        private readonly ObtenerSocioPorIdUseCase _obtenerSocio;
        private readonly CambiarEstadoSocioUseCase _cambiarEstado;

        public SocioController(
            RegistrarSocioUseCase registrarSocio,
            ActualizarSocioUseCase actualizarSocio,
            EliminarSocioUseCase eliminarSocio,
            ListarSociosUseCase listarSocios,
            ObtenerSocioPorIdUseCase obtenerSocio,
            CambiarEstadoSocioUseCase cambiarEstado)
        {
            _registrarSocio = registrarSocio;
            _actualizarSocio = actualizarSocio;
            _eliminarSocio = eliminarSocio;
            _listarSocios = listarSocios;
            _obtenerSocio = obtenerSocio;
            _cambiarEstado = cambiarEstado;
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar([FromBody] SocioCreateDTO dto)
        {
            try
            {
                var socio = await _registrarSocio.Ejecutar(dto);
                return Ok(socio);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpGet("listar")]
        public async Task<IActionResult> Listar()
        {
            var socios = await _listarSocios.Ejecutar();
            return Ok(socios);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Obtener(Guid id)
        {
            var socio = await _obtenerSocio.Ejecutar(id);
            return Ok(socio);
        }

        [HttpPut("actualizar")]
        public async Task<IActionResult> Actualizar([FromBody] SocioUpdateDTO dto)
        {
            var socio = new Socio
            {
                Id = dto.Id,
                CedulaIdentidad = dto.CedulaIdentidad,
                Profesion = dto.Profesion,
                EstadoSocio = dto.EstadoSocio
            };
            await _actualizarSocio.Ejecutar(socio);
            return Ok(new { mensaje = "Socio actualizado correctamente" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(Guid id)
        {
            await _eliminarSocio.Ejecutar(id);
            return Ok(new { mensaje = "Socio eliminado correctamente" });
        }

        [HttpPut("{id}/estado")]
        public async Task<IActionResult> CambiarEstado(Guid id, [FromBody] string estado)
        {
            await _cambiarEstado.Ejecutar(id, estado);
            return Ok(new { mensaje = $"Estado del socio cambiado a {estado}" });
        }
    }
}
