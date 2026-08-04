using Ordenes.DAL.Entidades;

namespace Ordenes.DAL.Repositorios
{
    public interface IOrdenRepositorio
    {
        Task<List<Orden>> ObtenerTodasAsync();

        Task<Orden?> ObtenerPorIdAsync(int id);

        Task<Orden> CrearAsync(Orden orden);

        Task<bool> CancelarAsync(int id);
    }
}