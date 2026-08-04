using System.ComponentModel.DataAnnotations;

namespace Ordenes.BLL.Dtos
{
    public class CrearOrdenDto
    {
        [Required]
        public List<OrdenDetalleDto> Detalles { get; set; }
            = new();
    }
}