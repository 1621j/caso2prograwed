using Microsoft.EntityFrameworkCore;
using Ordenes.DAL.Data;
using Ordenes.DAL.Entidades;

namespace Ordenes.DAL.Repositorios
{
    public class OrdenRepositorio : IOrdenRepositorio
    {
        private readonly OrdenesDbContext _context;

        public OrdenRepositorio(OrdenesDbContext context)
        {
            _context = context;
        }

        public async Task<List<Orden>> ObtenerTodasAsync()
        {
            return await _context.Ordenes
                .AsNoTracking()
                .Include(o => o.Detalles)
                .OrderByDescending(o => o.Fecha)
                .ToListAsync();
        }

        public async Task<Orden?> ObtenerPorIdAsync(int id)
        {
            return await _context.Ordenes
                .AsNoTracking()
                .Include(o => o.Detalles)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<Orden> CrearAsync(Orden orden)
        {
            await _context.Ordenes.AddAsync(orden);
            await _context.SaveChangesAsync();

            return orden;
        }

        public async Task<bool> CancelarAsync(int id)
        {
            Orden? orden = await _context.Ordenes
                .FirstOrDefaultAsync(o => o.Id == id);

            if (orden == null)
            {
                return false;
            }

            if (orden.Estado == "Cancelada")
            {
                return false;
            }

            orden.Estado = "Cancelada";

            await _context.SaveChangesAsync();

            return true;
        }
    }
}