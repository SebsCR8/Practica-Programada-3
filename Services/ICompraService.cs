using EventTicketingSystem.Models;
using EventTicketingSystem.Repositories;

namespace EventTicketingSystem.Services
{
    public interface ICompraService
{
    Task<(bool Exito, string Mensaje, Compra? Compra)> RegistrarCompraAsync(Compra compra);
    Task<List<Compra>> ObtenerTodasAsync();
}
}