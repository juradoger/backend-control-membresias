using Aplicacion.DTOs.Plan;
using Aplicacion.UseCases.Planes;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlanController : ControllerBase
    {
        private readonly CrearPlanUseCase _crearPlan;
        private readonly ActualizarPlanUseCase _actualizarPlan;
        private readonly EliminarPlanUseCase _eliminarPlan;
        private readonly ListarPlanesUseCase _listarPlanes;
        private readonly ObtenerPlanPorIdUseCase _obtenerPlan;

        public PlanController(
            CrearPlanUseCase crearPlan,
            ActualizarPlanUseCase actualizarPlan,
            EliminarPlanUseCase eliminarPlan,
            ListarPlanesUseCase listarPlanes,
            ObtenerPlanPorIdUseCase obtenerPlan)
        {
            _crearPlan = crearPlan;
            _actualizarPlan = actualizarPlan;
            _eliminarPlan = eliminarPlan;
            _listarPlanes = listarPlanes;
            _obtenerPlan = obtenerPlan;
        }

        [HttpPost("crear")]
        public async Task<IActionResult> Crear([FromBody] PlanCreateDTO dto)
        {
            try
            {
                var plan = await _crearPlan.Ejecutar(dto);
                return Ok(plan);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpGet("listar")]
        public async Task<IActionResult> Listar()
        {
            var planes = await _listarPlanes.Ejecutar();
            return Ok(planes);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Obtener(Guid id)
        {
            var plan = await _obtenerPlan.Ejecutar(id);
            return Ok(plan);
        }

        [HttpPut("actualizar")]
        public async Task<IActionResult> Actualizar([FromBody] PlanUpdateDTO dto)
        {
            await _actualizarPlan.Ejecutar(dto);
            return Ok(new { mensaje = "Plan actualizado correctamente" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(Guid id)
        {
            await _eliminarPlan.Ejecutar(id);
            return Ok(new { mensaje = "Plan eliminado correctamente" });
        }
    }
}
