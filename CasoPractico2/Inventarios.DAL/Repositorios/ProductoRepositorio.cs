using Inventarios.DAL.Data;
using Inventarios.DAL.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Inventarios.DAL.Repositorios
{
    public class ProductoRepositorio : IProductoRepositorio
    {
        private readonly InventarioDbContext _context;

        public ProductoRepositorio(InventarioDbContext context)
        {
            _context = context;
        }

        public async Task<List<Producto>> ObtenerTodosAsync()
        {
            return await _context.Productos
                .AsNoTracking()
                .OrderBy(p => p.Nombre)
                .ToListAsync();
        }

        public async Task<Producto?> ObtenerPorIdAsync(int id)
        {
            return await _context.Productos
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Producto> CrearAsync(Producto producto)
        {
            await _context.Productos.AddAsync(producto);
            await _context.SaveChangesAsync();

            return producto;
        }

        public async Task<bool> ActualizarAsync(Producto producto)
        {
            Producto? productoActual =
                await _context.Productos.FindAsync(producto.Id);

            if (productoActual == null)
            {
                return false;
            }

            productoActual.Nombre = producto.Nombre;
            productoActual.Descripcion = producto.Descripcion;
            productoActual.Precio = producto.Precio;
            productoActual.Stock = producto.Stock;
            productoActual.Disponible = producto.Disponible;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ActualizarStockAsync(
            int id,
            int cantidad,
            bool sumar)
        {
            Producto? producto =
                await _context.Productos.FindAsync(id);

            if (producto == null || cantidad <= 0)
            {
                return false;
            }

            if (!sumar && producto.Stock < cantidad)
            {
                return false;
            }

            if (sumar)
            {
                producto.Stock += cantidad;
            }
            else
            {
                producto.Stock -= cantidad;
            }

            await _context.SaveChangesAsync();

            return true;
        }
    }
}