using EventTicketingSystem.Models;
using EventTicketingSystem.Repositories;

namespace EventTicketingSystem.Services
{
    public interface IEventoService
{
    Task<List<Evento>> ObtenerTodosAsync();
    Task<Evento?> ObtenerPorIdAsync(int id);
    Task<Evento> CrearAsync(Evento evento);
}
}