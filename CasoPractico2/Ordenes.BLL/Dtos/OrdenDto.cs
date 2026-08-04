namespace Ordenes.BLL.Dtos
{
    public class OrdenDto
    {
        public int Id { get; set; }

        public DateTime Fecha { get; set; }

        public string Estado { get; set; } = "";

        public decimal Total { get; set; }

        public List<OrdenDetalleDto> Detalles { get; set; }
            = new();
    }
}