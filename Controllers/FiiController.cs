using Microsoft.AspNetCore.Mvc;
using Finneo.Models;
using Finneo.Services;

namespace Finneo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FiiController : ControllerBase
    {
        private readonly FiiService _service;

        public FiiController()
        {
            _service = new FiiService(); // scraping direto, não precisa de token
        }

        [HttpPost("carteira")]
        public async Task<IActionResult> ConsultarCarteira([FromBody] List<FiiInfo> carteira)
        {
            if (carteira == null || !carteira.Any())
                return BadRequest("Lista de FIIs não pode ser vazia.");

            var resultado = await _service.GerarCarteiraFiisAsync(carteira);
            return Ok(resultado);
        }
    }
}
