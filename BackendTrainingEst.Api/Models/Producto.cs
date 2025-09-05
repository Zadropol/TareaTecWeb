using System.Runtime.Serialization;

namespace BackendTrainingEst.Api.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;

        public decimal Precio { get; set; }
    }
}
