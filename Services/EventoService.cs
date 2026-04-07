using EventTicketingSystem.Models;
using EventTicketingSystem.Repositories;

namespace EventTicketingSystem.Services
{
    public class EventoService : IEventoService
{
    private readonly IEventoRepository _eventoRepository;

    public EventoService(IEventoRepository eventoRepository)
    {
        _eventoRepository = eventoRepository;
    }

    public async Task<List<Evento>> ObtenerTodosAsync()
    {
        return await _eventoRepository.ObtenerTodosAsync();
    }

    public async Task<Evento?> ObtenerPorIdAsync(int id)
    {
        return await _eventoRepository.ObtenerPorIdAsync(id);
    }

    public async Task<Evento> CrearAsync(Evento evento)
    {
        return await _eventoRepository.AgregarAsync(evento);
    }
}
}