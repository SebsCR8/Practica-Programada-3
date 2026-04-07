using EventTicketingSystem.Models;

namespace EventTicketingSystem.Repositories
{
    public interface IEventoRepository
{
    Task<List<Evento>> ObtenerTodosAsync();
    Task<Evento?> ObtenerPorIdAsync(int id);
    Task<Evento> AgregarAsync(Evento evento);
    Task ActualizarAsync(Evento evento);
}
}