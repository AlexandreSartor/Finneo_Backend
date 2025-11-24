using Finneo.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class CryptoController : ControllerBase
{
    private readonly CryptoService _service;

    public CryptoController()
    {
        _service = new CryptoService();
    }

    [HttpPost("consultar")]
    public async Task<IActionResult> ConsultarCripto([FromBody] CarteiraRequest req)
    {
        var result = await _service.GerarCriptoAsync(req.Id, req.Quantidade);
        return Ok(result);
    }
}

public class CarteiraRequest
{
    public string Id { get; set; }
    public decimal Quantidade { get; set; }
}
