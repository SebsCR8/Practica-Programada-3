using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace EventTicketingSystem.Models
{
    public class Evento
    {
        public int Id { get; set; }

        [Required]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        public DateTime Fecha { get; set; }

        [Required]
        public string Lugar { get; set; } = string.Empty;

        [Range(0.01, double.MaxValue)]
        public decimal Precio { get; set; }

        [Range(0, int.MaxValue)]
        public int CantidadDisponible { get; set; }

        [JsonIgnore]
        public ICollection<Compra> Compras { get; set; } = new List<Compra>();
    }
}