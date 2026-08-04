using Inventarios.BLL.Dtos;
using Inventarios.BLL.Services;
using Microsoft.AspNetCore.Mvc;

namespace Inventarios.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductosController : ControllerBase
    {
        private readonly IProductoService _productoService;

        public ProductosController(IProductoService productoService)
        {
            _productoService = productoService;
        }

        [HttpGet]
        public async Task<ActionResult<List<ProductoDto>>> ObtenerTodos()
        {
            List<ProductoDto> productos =
                await _productoService.ObtenerTodosAsync();

            return Ok(productos);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProductoDto>> ObtenerPorId(int id)
        {
            ProductoDto? producto =
                await _productoService.ObtenerPorIdAsync(id);

            if (producto == null)
            {
                return NotFound(new
                {
                    mensaje = "El producto no existe."
                });
            }

            return Ok(producto);
        }

        [HttpPost]
        public async Task<ActionResult<ProductoDto>> Crear(
            [FromBody] ProductoDto productoDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            ProductoDto productoCreado =
                await _productoService.CrearAsync(productoDto);

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = productoCreado.Id },
                productoCreado);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Actualizar(
            int id,
            [FromBody] ProductoDto productoDto)
        {
            if (id != productoDto.Id)
            {
                return BadRequest(new
                {
                    mensaje = "El identificador no coincide."
                });
            }

            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            ResultadoDto resultado =
                await _productoService.ActualizarAsync(productoDto);

            if (!resultado.Exitoso)
            {
                return NotFound(resultado);
            }

            return Ok(resultado);
        }

        [HttpPatch("{id:int}/stock")]
        public async Task<IActionResult> ActualizarStock(
            int id,
            [FromBody] ActualizarStockDto dto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            ResultadoDto resultado =
                await _productoService.ActualizarStockAsync(id, dto);

            if (!resultado.Exitoso)
            {
                return BadRequest(resultado);
            }

            return Ok(resultado);
        }

        [HttpGet("{id:int}/stock")]
        public async Task<IActionResult> VerificarStock(
            int id,
            [FromQuery] int cantidad)
        {
            ProductoDto? producto =
                await _productoService.ObtenerPorIdAsync(id);

            if (producto == null)
            {
                return NotFound(new
                {
                    mensaje = "El producto no existe."
                });
            }

            if (cantidad <= 0)
            {
                return BadRequest(new
                {
                    mensaje = "La cantidad debe ser mayor que cero."
                });
            }

            bool hayStock =
                producto.Disponible &&
                producto.Stock >= cantidad;

            return Ok(new
            {
                productoId = producto.Id,
                producto = producto.Nombre,
                cantidadSolicitada = cantidad,
                stockActual = producto.Stock,
                disponible = producto.Disponible,
                hayStock,
                mensaje = hayStock
                    ? "Hay stock suficiente."
                    : "El producto no está disponible o no tiene stock suficiente."
            });
        }
    }
}