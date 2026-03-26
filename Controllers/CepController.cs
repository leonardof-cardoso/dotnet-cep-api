using dotnet_cep_api.Models;
using dotnet_cep_api.Services;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_cep_api.Controllers;

[ApiController]
[Route("cep")]
public class CepController : ControllerBase
{
    private readonly CepService _cepService;

    public CepController(CepService cepService)
    {
        _cepService = cepService;
    }

    [HttpGet("{cep}")]
    [ProducesResponseType(typeof(CepResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCep(string cep)
    {
        var endereco = await _cepService.GetCep(cep);

        if (endereco is null)
        {
            return NotFound(new
            {
                message = "CEP invalido ou nao encontrado."
            });
        }

        return Ok(endereco);
    }
}
