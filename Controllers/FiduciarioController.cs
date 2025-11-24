using Finneo.Models;
using Finneo.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class FiduciarioController : ControllerBase
{
    private readonly FiduciarioService _service;

    public FiduciarioController(FiduciarioService service)
    {
        _service = service;
    }

    [HttpPost("carteira")]
    public async Task<IActionResult> GerarCarteira([FromBody] List<AtivoB3Info> carteira)
    {
        var resultado = await _service.GerarCarteiraFiduciariaAsync(carteira);
        return Ok(resultado);
    }
}
