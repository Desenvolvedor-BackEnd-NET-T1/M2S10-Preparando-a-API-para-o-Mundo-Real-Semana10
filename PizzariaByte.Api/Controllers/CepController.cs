using Microsoft.AspNetCore.Mvc;
using PizzariaByte.Api.Modelos;
using PizzariaByte.Api.Servicos;
using Polly;

namespace PizzariaByte.Api.Controllers;

// S10, aula 2 (desafio). O endereço de um CEP.
[ApiController]
[Route("api/[controller]")]
public class CepController : ControllerBase
{
    readonly CepService _cep;
    readonly ILogger<CepController> _log;

    public CepController(CepService cep,
        ILogger<CepController> log)
    {
        _cep = cep;
        _log = log;
    }

    // GET api/cep/88010000
    [HttpGet("{cep}")]
    public async Task<IActionResult> Buscar(string cep)
    {
        try
        {
            Endereco endereco = await _cep.BuscarAsync(cep);
            if (endereco == null)
                return NotFound(new
                {
                    erro = $"CEP não encontrado: {cep}"
                });
            return Ok(endereco);
        }
        catch (HttpRequestException erro)
        {
            return SemConsulta(cep, erro);
        }
        catch (ExecutionRejectedException erro)
        {
            return SemConsulta(cep, erro);
        }
    }

    // Plano B: o cliente digita o endereço
    IActionResult SemConsulta(string cep, Exception erro)
    {
        _log.LogWarning(erro,
            "Consulta de CEP indisponível: {Cep}", cep);
        return StatusCode(503, new
        {
            erro = "Consulta de CEP indisponível. " +
                   "Digite o endereço completo."
        });
    }
}
