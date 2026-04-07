using EventTicketingSystem.Models;
using EventTicketingSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventTicketingSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // usuario autenticado
    public class ComprasController : ControllerBase
    {
        private readonly ICompraService _compraService;

        public ComprasController(ICompraService compraService)
        {
            _compraService = compraService;
        }

        // POST: api/compras
        [HttpPost]
        public async Task<IActionResult> CrearCompra([FromBody] Compra compra)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var resultado = await _compraService.RegistrarCompraAsync(compra);

            if (!resultado.Exito)
                return BadRequest(new { message = resultado.Mensaje });

            return Ok(resultado.Compra);
        }

        // GET: api/compras
        [HttpGet]
        public async Task<IActionResult> ObtenerCompras()
        {
            var compras = await _compraService.ObtenerTodasAsync();
            return Ok(compras);
        }
    }
}