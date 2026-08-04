using System.Net.Http.Json;
using Ordenes.BLL.Dtos;
using Ordenes.DAL.Entidades;
using Ordenes.DAL.Repositorios;

namespace Ordenes.BLL.Services
{
    public class OrdenService : IOrdenService
    {
        private readonly IOrdenRepositorio _ordenRepositorio;
        private readonly HttpClient _inventariosClient;

        public OrdenService(
            IOrdenRepositorio ordenRepositorio,
            HttpClient inventariosClient)
        {
            _ordenRepositorio = ordenRepositorio;
            _inventariosClient = inventariosClient;
        }

        public async Task<List<OrdenDto>> ObtenerTodasAsync()
        {
            List<Orden> ordenes =
                await _ordenRepositorio.ObtenerTodasAsync();

            return ordenes.Select(MapearOrdenDto).ToList();
        }

        public async Task<OrdenDto?> ObtenerPorIdAsync(int id)
        {
            Orden? orden =
                await _ordenRepositorio.ObtenerPorIdAsync(id);

            return orden == null
                ? null
                : MapearOrdenDto(orden);
        }

        public async Task<ResultadoOrdenDto> CrearAsync(CrearOrdenDto dto)
        {
            if (dto.Detalles == null || dto.Detalles.Count == 0)
            {
                return Fallo(
                    "La orden debe contener al menos un producto.");
            }

            if (dto.Detalles.Any(d =>
                d.ProductoId <= 0 || d.Cantidad <= 0))
            {
                return Fallo(
                    "Los productos y las cantidades deben ser válidos.");
            }

            // Agrupa productos repetidos y suma sus cantidades.
            List<OrdenDetalleDto> detallesAgrupados =
                dto.Detalles
                    .GroupBy(d => d.ProductoId)
                    .Select(grupo => new OrdenDetalleDto
                    {
                        ProductoId = grupo.Key,
                        Cantidad = grupo.Sum(d => d.Cantidad)
                    })
                    .ToList();

            List<DetalleOrden> detallesOrden = new();

            // Primero valida todos los productos.
            foreach (OrdenDetalleDto detalle in detallesAgrupados)
            {
                ProductoInventarioDto? producto =
                    await ObtenerProductoInventarioAsync(
                        detalle.ProductoId);

                if (producto == null)
                {
                    return Fallo(
                        $"El producto {detalle.ProductoId} no existe.");
                }

                if (!producto.Disponible)
                {
                    return Fallo(
                        $"El producto '{producto.Nombre}' no está disponible.");
                }

                if (producto.Stock < detalle.Cantidad)
                {
                    return Fallo(
                        $"Stock insuficiente para '{producto.Nombre}'. " +
                        $"Solicitado: {detalle.Cantidad}. " +
                        $"Disponible: {producto.Stock}.");
                }

                detallesOrden.Add(new DetalleOrden
                {
                    ProductoId = producto.Id,
                    NombreProducto = producto.Nombre,
                    Cantidad = detalle.Cantidad,
                    PrecioUnitario = producto.Precio,
                    Subtotal = producto.Precio * detalle.Cantidad
                });
            }

            // Después descuenta el inventario.
            List<DetalleOrden> productosDescontados = new();

            foreach (DetalleOrden detalle in detallesOrden)
            {
                bool descontado = await ActualizarStockAsync(
                    detalle.ProductoId,
                    detalle.Cantidad,
                    sumar: false);

                if (!descontado)
                {
                    await RevertirStockAsync(productosDescontados);

                    return Fallo(
                        $"No fue posible descontar el stock de " +
                        $"'{detalle.NombreProducto}'.");
                }

                productosDescontados.Add(detalle);
            }

            Orden orden = new()
            {
                Fecha = DateTime.Now,
                Estado = "Activa",
                Total = detallesOrden.Sum(d => d.Subtotal),
                Detalles = detallesOrden
            };

            try
            {
                Orden ordenCreada =
                    await _ordenRepositorio.CrearAsync(orden);

                return new ResultadoOrdenDto
                {
                    Exitoso = true,
                    Mensaje =
                        $"Orden #{ordenCreada.Id} creada correctamente."
                };
            }
            catch
            {
                await RevertirStockAsync(productosDescontados);

                return Fallo(
                    "No fue posible guardar la orden. " +
                    "El inventario fue restaurado.");
            }
        }

        public async Task<ResultadoOrdenDto> CancelarAsync(int id)
        {
            Orden? orden =
                await _ordenRepositorio.ObtenerPorIdAsync(id);

            if (orden == null)
            {
                return Fallo("La orden no existe.");
            }

            if (orden.Estado == "Cancelada")
            {
                return Fallo("La orden ya se encuentra cancelada.");
            }

            List<DetalleOrden> stockRestaurado = new();

            // Devuelve al inventario las cantidades de la orden.
            foreach (DetalleOrden detalle in orden.Detalles)
            {
                bool restaurado = await ActualizarStockAsync(
                    detalle.ProductoId,
                    detalle.Cantidad,
                    sumar: true);

                if (!restaurado)
                {
                    await DeshacerRestauracionAsync(stockRestaurado);

                    return Fallo(
                        $"No fue posible restaurar el stock de " +
                        $"'{detalle.NombreProducto}'.");
                }

                stockRestaurado.Add(detalle);
            }

            bool cancelada =
                await _ordenRepositorio.CancelarAsync(id);

            if (!cancelada)
            {
                await DeshacerRestauracionAsync(stockRestaurado);

                return Fallo(
                    "No fue posible cancelar la orden.");
            }

            return new ResultadoOrdenDto
            {
                Exitoso = true,
                Mensaje =
                    "Orden cancelada y stock restaurado correctamente."
            };
        }

        private async Task<ProductoInventarioDto?>
            ObtenerProductoInventarioAsync(int productoId)
        {
            HttpResponseMessage respuesta =
                await _inventariosClient.GetAsync(
                    $"api/Productos/{productoId}");

            if (!respuesta.IsSuccessStatusCode)
            {
                return null;
            }

            return await respuesta.Content
                .ReadFromJsonAsync<ProductoInventarioDto>();
        }

        private async Task<bool> ActualizarStockAsync(
            int productoId,
            int cantidad,
            bool sumar)
        {
            var solicitud = new
            {
                cantidad,
                sumar
            };

            HttpResponseMessage respuesta =
                await _inventariosClient.PatchAsJsonAsync(
                    $"api/Productos/{productoId}/stock",
                    solicitud);

            return respuesta.IsSuccessStatusCode;
        }

        private async Task RevertirStockAsync(
            IEnumerable<DetalleOrden> detalles)
        {
            foreach (DetalleOrden detalle in detalles)
            {
                await ActualizarStockAsync(
                    detalle.ProductoId,
                    detalle.Cantidad,
                    sumar: true);
            }
        }

        private async Task DeshacerRestauracionAsync(
            IEnumerable<DetalleOrden> detalles)
        {
            foreach (DetalleOrden detalle in detalles)
            {
                await ActualizarStockAsync(
                    detalle.ProductoId,
                    detalle.Cantidad,
                    sumar: false);
            }
        }

        private static OrdenDto MapearOrdenDto(Orden orden)
        {
            return new OrdenDto
            {
                Id = orden.Id,
                Fecha = orden.Fecha,
                Estado = orden.Estado,
                Total = orden.Total,
                Detalles = orden.Detalles.Select(detalle =>
                    new OrdenDetalleDto
                    {
                        ProductoId = detalle.ProductoId,
                        NombreProducto = detalle.NombreProducto,
                        Cantidad = detalle.Cantidad,
                        PrecioUnitario = detalle.PrecioUnitario,
                        Subtotal = detalle.Subtotal
                    }).ToList()
            };
        }

        private static ResultadoOrdenDto Fallo(string mensaje)
        {
            return new ResultadoOrdenDto
            {
                Exitoso = false,
                Mensaje = mensaje
            };
        }

        private class ProductoInventarioDto
        {
            public int Id { get; set; }

            public string Nombre { get; set; } = string.Empty;

            public decimal Precio { get; set; }

            public int Stock { get; set; }

            public bool Disponible { get; set; }
        }
    }
}