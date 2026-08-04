using Inventarios.BLL.Dtos;

namespace Inventarios.BLL.Services
{
    public interface IProductoService
    {
        Task<List<ProductoDto>> ObtenerTodosAsync();

        Task<ProductoDto?> ObtenerPorIdAsync(int id);

        Task<ProductoDto> CrearAsync(ProductoDto productoDto);

        Task<ResultadoDto> ActualizarAsync(ProductoDto productoDto);

        Task<ResultadoDto> ActualizarStockAsync(int id, ActualizarStockDto dto);
    }
}