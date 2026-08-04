namespace Inventarios.MVC.Models.Ordenes
{
    public class OrdenViewModel
    {
        public int Id { get; set; }

        public DateTime Fecha { get; set; }

        public string Estado { get; set; } = string.Empty;

        public decimal Total { get; set; }

        public List<OrdenDetalleViewModel> Detalles { get; set; } = new();
    }
}