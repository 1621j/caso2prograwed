using Ordenes.BLL.Dtos;

namespace Ordenes.BLL.Services
{
    public interface IOrdenService
    {
        Task<List<OrdenDto>> ObtenerTodasAsync();

        Task<OrdenDto?> ObtenerPorIdAsync(int id);

        Task<ResultadoOrdenDto> CrearAsync(CrearOrdenDto dto);

        Task<ResultadoOrdenDto> CancelarAsync(int id);
    }
}