using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using PizzariaByte.Api.Opcoes;

namespace PizzariaByte.Api.Controllers;

// S10, aula 1. Mostra a configuração que a API
// carregou e em que ambiente ela está rodando.
[ApiController]
[Route("api/[controller]")]
public class LojaController : ControllerBase
{
    readonly LojaOpcoes _loja;
    readonly IWebHostEnvironment _ambiente;

    public LojaController(IOptions<LojaOpcoes> loja,
        IWebHostEnvironment ambiente)
    {
        _loja = loja.Value;
        _ambiente = ambiente;
    }

    // GET api/loja
    [HttpGet]
    public IActionResult Info()
    {
        return Ok(new
        {
            nome = _loja.Nome,
            telefone = _loja.Telefone,
            tempoDeEntrega = _loja.TempoDeEntregaMinutos,
            ambiente = _ambiente.EnvironmentName,
        });
    }
}
