using EventTicketingSystem.Data;
using EventTicketingSystem.Models;
using Microsoft.EntityFrameworkCore;


namespace EventTicketingSystem.Repositories
{
    public class CompraRepository : ICompraRepository
{
    private readonly ApplicationDbContext _context;

    public CompraRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Compra> AgregarAsync(Compra compra)
    {
        _context.Compras.Add(compra);
        await _context.SaveChangesAsync();
        return compra;
    }

    public async Task<List<Compra>> ObtenerTodasAsync()
    {
        return await _context.Compras
            .Include(c => c.Evento)
            .ToListAsync();
    }
}
}