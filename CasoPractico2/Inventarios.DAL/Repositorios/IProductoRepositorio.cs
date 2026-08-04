using Inventarios.DAL.Entidades;

namespace Inventarios.DAL.Repositorios
{
    public interface IProductoRepositorio
    {
        Task<List<Producto>> ObtenerTodosAsync();
        Task<Producto?> ObtenerPorIdAsync(int id);
        Task<Producto> CrearAsync(Producto producto);
        Task<bool> ActualizarAsync(Producto producto);
        Task<bool> ActualizarStockAsync(int id, int cantidad, bool sumar);
    }
}