using System.ComponentModel.DataAnnotations;

namespace Inventarios.BLL.Dtos
{
    public class ActualizarStockDto
    {
        [Range(1, int.MaxValue,
            ErrorMessage = "La cantidad debe ser mayor que cero.")]
        public int Cantidad { get; set; }

        public bool Sumar { get; set; }
    }
}