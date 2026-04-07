using EventTicketingSystem.Models;
using EventTicketingSystem.Repositories;

namespace EventTicketingSystem.Services
{
    public class CompraService : ICompraService
{
    private readonly ICompraRepository _compraRepository;
    private readonly IEventoRepository _eventoRepository;

    public CompraService(ICompraRepository compraRepository, IEventoRepository eventoRepository)
    {
        _compraRepository = compraRepository;
        _eventoRepository = eventoRepository;
    }

    public async Task<(bool Exito, string Mensaje, Compra? Compra)> RegistrarCompraAsync(Compra compra)
    {
        var evento = await _eventoRepository.ObtenerPorIdAsync(compra.EventoId);

        if (evento == null)
            return (false, "Evento no encontrado.", null);

        if (compra.Cantidad <= 0)
            return (false, "La cantidad debe ser mayor que cero.", null);

        if (evento.CantidadDisponible < compra.Cantidad)
            return (false, "No hay suficientes tiquetes disponibles.", null);

        evento.CantidadDisponible -= compra.Cantidad;

        compra.Total = evento.Precio * compra.Cantidad;
        compra.FechaCompra = DateTime.Now;

        await _eventoRepository.ActualizarAsync(evento);
        var compraGuardada = await _compraRepository.AgregarAsync(compra);

        return (true, "Compra realizada con éxito.", compraGuardada);
    }

    public async Task<List<Compra>> ObtenerTodasAsync()
    {
        return await _compraRepository.ObtenerTodasAsync();
    }
}
}