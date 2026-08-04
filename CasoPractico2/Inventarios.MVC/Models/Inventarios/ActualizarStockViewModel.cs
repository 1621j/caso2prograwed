using System.ComponentModel.DataAnnotations;

namespace Inventarios.MVC.Models.Inventarios
{
    public class ActualizarStockViewModel
    {
        public int ProductoId { get; set; }

        public string NombreProducto { get; set; } = string.Empty;

        public int StockActual { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "La cantidad debe ser mayor que cero.")]
        public int Cantidad { get; set; }

        public bool Sumar { get; set; }
    }
}