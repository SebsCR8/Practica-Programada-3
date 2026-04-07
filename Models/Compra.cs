using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace EventTicketingSystem.Models
{
    public class Compra
    {
        public int Id { get; set; }

        [Required]
        public int EventoId { get; set; }

        [JsonIgnore]
        public Evento? Evento { get; set; }

        [Required]
        public string NombreCliente { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int Cantidad { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Total { get; set; }

        public DateTime FechaCompra { get; set; }
    }
}