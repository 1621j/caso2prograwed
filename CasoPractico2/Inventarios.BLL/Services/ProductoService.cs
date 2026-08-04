using Inventarios.BLL.Dtos;
using Inventarios.DAL.Entidades;
using Inventarios.DAL.Repositorios;

namespace Inventarios.BLL.Services
{
    public class ProductoService : IProductoService
    {
        private readonly IProductoRepositorio _productoRepositorio;

        public ProductoService(IProductoRepositorio productoRepositorio)
        {
            _productoRepositorio = productoRepositorio;
        }

        public async Task<List<ProductoDto>> ObtenerTodosAsync()
        {
            List<Producto> productos =
                await _productoRepositorio.ObtenerTodosAsync();

            return productos.Select(producto => new ProductoDto
            {
                Id = producto.Id,
                Nombre = producto.Nombre,
                Descripcion = producto.Descripcion,
                Precio = producto.Precio,
                Stock = producto.Stock,
                Disponible = producto.Disponible
            }).ToList();
        }

        public async Task<ProductoDto?> ObtenerPorIdAsync(int id)
        {
            Producto? producto =
                await _productoRepositorio.ObtenerPorIdAsync(id);

            if (producto == null)
            {
                return null;
            }

            return new ProductoDto
            {
                Id = producto.Id,
                Nombre = producto.Nombre,
                Descripcion = producto.Descripcion,
                Precio = producto.Precio,
                Stock = producto.Stock,
                Disponible = producto.Disponible
            };
        }

        public async Task<ProductoDto> CrearAsync(ProductoDto productoDto)
        {
            Producto producto = new()
            {
                Nombre = productoDto.Nombre.Trim(),
                Descripcion = productoDto.Descripcion.Trim(),
                Precio = productoDto.Precio,
                Stock = productoDto.Stock,
                Disponible = productoDto.Disponible
            };

            Producto productoCreado =
                await _productoRepositorio.CrearAsync(producto);

            productoDto.Id = productoCreado.Id;

            return productoDto;
        }

        public async Task<ResultadoDto> ActualizarAsync(
            ProductoDto productoDto)
        {
            Producto? productoExistente =
                await _productoRepositorio.ObtenerPorIdAsync(
                    productoDto.Id);

            if (productoExistente == null)
            {
                return new ResultadoDto
                {
                    Exitoso = false,
                    Mensaje = "El producto no existe."
                };
            }

            Producto producto = new()
            {
                Id = productoDto.Id,
                Nombre = productoDto.Nombre.Trim(),
                Descripcion = productoDto.Descripcion.Trim(),
                Precio = productoDto.Precio,
                Stock = productoDto.Stock,
                Disponible = productoDto.Disponible
            };

            bool actualizado =
                await _productoRepositorio.ActualizarAsync(producto);

            return new ResultadoDto
            {
                Exitoso = actualizado,
                Mensaje = actualizado
                    ? "Producto actualizado correctamente."
                    : "No fue posible actualizar el producto."
            };
        }

        public async Task<ResultadoDto> ActualizarStockAsync(
            int id,
            ActualizarStockDto dto)
        {
            Producto? producto =
                await _productoRepositorio.ObtenerPorIdAsync(id);

            if (producto == null)
            {
                return new ResultadoDto
                {
                    Exitoso = false,
                    Mensaje = "El producto no existe."
                };
            }

            if (dto.Cantidad <= 0)
            {
                return new ResultadoDto
                {
                    Exitoso = false,
                    Mensaje = "La cantidad debe ser mayor que cero."
                };
            }

            if (!dto.Sumar && producto.Stock < dto.Cantidad)
            {
                return new ResultadoDto
                {
                    Exitoso = false,
                    Mensaje =
                        $"Stock insuficiente. Stock actual: {producto.Stock}."
                };
            }

            bool actualizado =
                await _productoRepositorio.ActualizarStockAsync(
                    id,
                    dto.Cantidad,
                    dto.Sumar);

            return new ResultadoDto
            {
                Exitoso = actualizado,
                Mensaje = actualizado
                    ? "Stock actualizado correctamente."
                    : "No fue posible actualizar el stock."
            };
        }
    }
}