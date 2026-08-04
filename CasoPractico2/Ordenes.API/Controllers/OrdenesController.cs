using Microsoft.AspNetCore.Mvc;
using Ordenes.BLL.Dtos;
using Ordenes.BLL.Services;

namespace Ordenes.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdenesController : ControllerBase
    {
        private readonly IOrdenService _ordenService;

        public OrdenesController(IOrdenService ordenService)
        {
            _ordenService = ordenService;
        }

        [HttpGet]
        public async Task<ActionResult<List<OrdenDto>>> ObtenerTodas()
        {
            List<OrdenDto> ordenes =
                await _ordenService.ObtenerTodasAsync();

            return Ok(ordenes);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<OrdenDto>> ObtenerPorId(int id)
        {
            OrdenDto? orden =
                await _ordenService.ObtenerPorIdAsync(id);

            if (orden == null)
            {
                return NotFound(new
                {
                    mensaje = "La orden no existe."
                });
            }

            return Ok(orden);
        }

        [HttpPost]
        public async Task<IActionResult> Crear(
            [FromBody] CrearOrdenDto dto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            ResultadoOrdenDto resultado =
                await _ordenService.CrearAsync(dto);

            if (!resultado.Exitoso)
            {
                return BadRequest(resultado);
            }

            return Ok(resultado);
        }

        [HttpPatch("{id:int}/cancelar")]
        public async Task<IActionResult> Cancelar(int id)
        {
            ResultadoOrdenDto resultado =
                await _ordenService.CancelarAsync(id);

            if (!resultado.Exitoso)
            {
                return BadRequest(resultado);
            }

            return Ok(resultado);
        }
    }
}