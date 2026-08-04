using Inventarios.MVC.Models.Inventarios;

namespace Inventarios.MVC.Models.Ordenes
{
    public class CrearOrdenViewModel
    {
        public List<ProductoViewModel> Productos { get; set; }
            = new List<ProductoViewModel>();

        public List<OrdenDetalleViewModel> Detalles { get; set; }
            = new List<OrdenDetalleViewModel>();
    }
}