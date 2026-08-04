using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Inventarios.MVC.Models;
using Inventarios.MVC.Models.Inventarios;
using Microsoft.AspNetCore.Mvc;

namespace Inventarios.MVC.Controllers
{
    public class ProductosController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public ProductosController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var cliente =
                    _httpClientFactory.CreateClient(
                        "InventariosApi");

                var respuesta =
                    await cliente.GetAsync(
                        "api/Productos");

                if (!respuesta.IsSuccessStatusCode)
                {
                    ViewBag.Error =
                        "No fue posible obtener los productos.";

                    return View(
                        new List<ProductoViewModel>());
                }

                var productos =
                    await respuesta.Content
                        .ReadFromJsonAsync<
                            List<ProductoViewModel>>();

                return View(
                    productos ??
                    new List<ProductoViewModel>());
            }
            catch (HttpRequestException)
            {
                ViewBag.Error =
                    "No fue posible conectar con Inventarios.API. Verifique que el servicio esté ejecutándose.";

                return View(
                    new List<ProductoViewModel>());
            }
        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View(new ProductoViewModel
            {
                Disponible = true
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(
            ProductoViewModel producto)
        {
            if (!ModelState.IsValid)
            {
                return View(producto);
            }

            var cliente =
                _httpClientFactory.CreateClient("InventariosApi");

            var contenido = new StringContent(
                JsonSerializer.Serialize(producto),
                Encoding.UTF8,
                "application/json");

            var respuesta =
                await cliente.PostAsync(
                    "api/Productos",
                    contenido);

            if (respuesta.IsSuccessStatusCode)
            {
                TempData["Mensaje"] =
                    "Producto creado correctamente.";

                return RedirectToAction(nameof(Index));
            }

            var resultado =
                await LeerResultadoAsync(respuesta);

            ViewBag.Error =
                resultado?.Mensaje
                ?? "No fue posible crear el producto.";

            return View(producto);
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var producto =
                await ObtenerProductoAsync(id);

            if (producto == null)
            {
                TempData["Error"] =
                    "El producto solicitado no existe.";

                return RedirectToAction(nameof(Index));
            }

            return View(producto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(
            ProductoViewModel producto)
        {
            if (!ModelState.IsValid)
            {
                return View(producto);
            }

            var cliente =
                _httpClientFactory.CreateClient("InventariosApi");

            var contenido = new StringContent(
                JsonSerializer.Serialize(producto),
                Encoding.UTF8,
                "application/json");

            var respuesta =
                await cliente.PutAsync(
                    $"api/Productos/{producto.Id}",
                    contenido);

            if (respuesta.IsSuccessStatusCode)
            {
                TempData["Mensaje"] =
                    "Producto actualizado correctamente.";

                return RedirectToAction(nameof(Index));
            }

            var resultado =
                await LeerResultadoAsync(respuesta);

            ViewBag.Error =
                resultado?.Mensaje
                ?? "No fue posible actualizar el producto.";

            return View(producto);
        }

        [HttpGet]
        public async Task<IActionResult> Detalle(int id)
        {
            var producto =
                await ObtenerProductoAsync(id);

            if (producto == null)
            {
                TempData["Error"] =
                    "El producto solicitado no existe.";

                return RedirectToAction(nameof(Index));
            }

            return View(producto);
        }

        [HttpGet]
        public async Task<IActionResult> Stock(int id)
        {
            var producto =
                await ObtenerProductoAsync(id);

            if (producto == null)
            {
                TempData["Error"] =
                    "El producto solicitado no existe.";

                return RedirectToAction(nameof(Index));
            }

            var modelo = new ActualizarStockViewModel
            {
                ProductoId = producto.Id,
                NombreProducto = producto.Nombre,
                StockActual = producto.Stock,
                Cantidad = 1,
                Sumar = true
            };

            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Stock(
            ActualizarStockViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            var cliente =
                _httpClientFactory.CreateClient("InventariosApi");

            var solicitud = new
            {
                cantidad = modelo.Cantidad,
                sumar = modelo.Sumar
            };

            var respuesta =
                await cliente.PatchAsJsonAsync(
                    $"api/Productos/{modelo.ProductoId}/stock",
                    solicitud);

            var resultado =
                await LeerResultadoAsync(respuesta);

            if (!respuesta.IsSuccessStatusCode)
            {
                ViewBag.Error =
                    resultado?.Mensaje
                    ?? "No fue posible actualizar el stock.";

                return View(modelo);
            }

            TempData["Mensaje"] =
                resultado?.Mensaje
                ?? "Stock actualizado correctamente.";

            return RedirectToAction(nameof(Index));
        }

        private async Task<ProductoViewModel?>
            ObtenerProductoAsync(int id)
        {
            var cliente =
                _httpClientFactory.CreateClient("InventariosApi");

            var respuesta =
                await cliente.GetAsync(
                    $"api/Productos/{id}");

            if (!respuesta.IsSuccessStatusCode)
            {
                return null;
            }

            return await respuesta.Content
                .ReadFromJsonAsync<ProductoViewModel>();
        }

        private static async Task<ResultadoApiViewModel?>
            LeerResultadoAsync(HttpResponseMessage respuesta)
        {
            try
            {
                return await respuesta.Content
                    .ReadFromJsonAsync<ResultadoApiViewModel>();
            }
            catch
            {
                return null;
            }
        }
    }
}