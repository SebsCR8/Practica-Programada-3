using EventTicketingSystem.Models;
using EventTicketingSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventTicketingSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Solo usuarios logueados
    public class EventosController : ControllerBase
    {
        private readonly IEventoService _eventoService;

        public EventosController(IEventoService eventoService)
        {
            _eventoService = eventoService;
        }

        // GET: api/eventos
        [HttpGet]
        public async Task<IActionResult> ObtenerEventos()
        {
            var eventos = await _eventoService.ObtenerTodosAsync();
            return Ok(eventos);
        }

        // GET: api/eventos/5
        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerEvento(int id)
        {
            var evento = await _eventoService.ObtenerPorIdAsync(id);

            if (evento == null)
                return NotFound(new { message = "Evento no encontrado." });

            return Ok(evento);
        }

        // POST: api/eventos
        [HttpPost]
        [Authorize(Roles = "Admin")] // SOLO ADMIN
        public async Task<IActionResult> CrearEvento([FromBody] Evento evento)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var nuevoEvento = await _eventoService.CrearAsync(evento);

            return Ok(nuevoEvento);
        }
    }
}