using EventTicketingSystem.Models;

namespace EventTicketingSystem.Repositories
{
    public interface ICompraRepository
{
    Task<Compra> AgregarAsync(Compra compra);
    Task<List<Compra>> ObtenerTodasAsync();
}
}