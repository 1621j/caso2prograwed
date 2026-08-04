using System.Net.Http.Json;
using Inventarios.MVC.Models;
using Inventarios.MVC.Models.Inventarios;
using Inventarios.MVC.Models.Ordenes;
using Microsoft.AspNetCore.Mvc;

namespace Inventarios.MVC.Controllers
{
    public class OrdenesController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public OrdenesController(
            IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                var cliente =
                    _httpClientFactory.CreateClient(
                        "OrdenesApi");

                var respuesta =
                    await cliente.GetAsync(
                        "api/Ordenes");

                if (!respuesta.IsSuccessStatusCode)
                {
                    ViewBag.Error =
                        "No fue posible obtener las órdenes.";

                    return View(
                        new List<OrdenViewModel>());
                }

                var ordenes =
                    await respuesta.Content
                        .ReadFromJsonAsync<
                            List<OrdenViewModel>>();

                return View(
                    ordenes ??
                    new List<OrdenViewModel>());
            }
            catch (HttpRequestException)
            {
                ViewBag.Error =
                    "No fue posible conectar con Ordenes.API. Verifique que el servicio esté ejecutándose.";

                return View(
                    new List<OrdenViewModel>());
            }
        }

        [HttpGet]
        public async Task<IActionResult> Detalle(int id)
        {
            var cliente =
                _httpClientFactory.CreateClient("OrdenesApi");

            var respuesta =
                await cliente.GetAsync($"api/Ordenes/{id}");

            if (!respuesta.IsSuccessStatusCode)
            {
                TempData["Error"] =
                    "La orden solicitada no existe.";

                return RedirectToAction(nameof(Index));
            }

            var orden = await respuesta.Content
                .ReadFromJsonAsync<OrdenViewModel>();

            if (orden == null)
            {
                TempData["Error"] =
                    "No fue posible cargar la orden.";

                return RedirectToAction(nameof(Index));
            }

            return View(orden);
        }

        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            var modelo = new CrearOrdenViewModel();

            await CargarProductosAsync(modelo);

            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(
            CrearOrdenViewModel modelo)
        {
            modelo.Detalles = modelo.Detalles
                .Where(detalle =>
                    detalle.ProductoId > 0 &&
                    detalle.Cantidad > 0)
                .ToList();

            if (modelo.Detalles.Count == 0)
            {
                ViewBag.Error =
                    "Debe seleccionar al menos un producto.";

                await CargarProductosAsync(modelo);

                return View(modelo);
            }

            var solicitud = new
            {
                detalles = modelo.Detalles.Select(detalle => new
                {
                    productoId = detalle.ProductoId,
                    cantidad = detalle.Cantidad
                }).ToList()
            };

            var cliente =
                _httpClientFactory.CreateClient("OrdenesApi");

            var respuesta =
                await cliente.PostAsJsonAsync(
                    "api/Ordenes",
                    solicitud);

            var resultado = await LeerResultadoAsync(respuesta);

            if (!respuesta.IsSuccessStatusCode)
            {
                ViewBag.Error =
                    resultado?.Mensaje
                    ?? "No fue posible crear la orden.";

                await CargarProductosAsync(modelo);

                return View(modelo);
            }

            TempData["Mensaje"] =
                resultado?.Mensaje
                ?? "Orden creada correctamente.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancelar(int id)
        {
            var cliente =
                _httpClientFactory.CreateClient("OrdenesApi");

            using var solicitud = new HttpRequestMessage(
                HttpMethod.Patch,
                $"api/Ordenes/{id}/cancelar");

            var respuesta =
                await cliente.SendAsync(solicitud);

            var resultado =
                await LeerResultadoAsync(respuesta);

            if (!respuesta.IsSuccessStatusCode)
            {
                TempData["Error"] =
                    resultado?.Mensaje
                    ?? "No fue posible cancelar la orden.";

                return RedirectToAction(nameof(Index));
            }

            TempData["Mensaje"] =
                resultado?.Mensaje
                ?? "Orden cancelada correctamente.";

            return RedirectToAction(nameof(Index));
        }

        private async Task CargarProductosAsync(
            CrearOrdenViewModel modelo)
        {
            var cantidadesSeleccionadas =
                modelo.Detalles
                    .GroupBy(detalle => detalle.ProductoId)
                    .ToDictionary(
                        grupo => grupo.Key,
                        grupo => grupo.Sum(x => x.Cantidad));

            var cliente =
                _httpClientFactory.CreateClient("InventariosApi");

            var respuesta =
                await cliente.GetAsync("api/Productos");

            if (!respuesta.IsSuccessStatusCode)
            {
                modelo.Productos =
                    new List<ProductoViewModel>();

                modelo.Detalles =
                    new List<OrdenDetalleViewModel>();

                return;
            }

            var productos = await respuesta.Content
                .ReadFromJsonAsync<List<ProductoViewModel>>()
                ?? new List<ProductoViewModel>();

            modelo.Productos = productos
                .OrderBy(producto => producto.Nombre)
                .ToList();

            modelo.Detalles = modelo.Productos
                .Select(producto =>
                    new OrdenDetalleViewModel
                    {
                        ProductoId = producto.Id,
                        NombreProducto = producto.Nombre,
                        PrecioUnitario = producto.Precio,
                        Cantidad =
                            cantidadesSeleccionadas.TryGetValue(
                                producto.Id,
                                out int cantidad)
                                ? cantidad
                                : 0
                    })
                .ToList();
        }

        private static async Task<ResultadoApiViewModel?>
            LeerResultadoAsync(
                HttpResponseMessage respuesta)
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