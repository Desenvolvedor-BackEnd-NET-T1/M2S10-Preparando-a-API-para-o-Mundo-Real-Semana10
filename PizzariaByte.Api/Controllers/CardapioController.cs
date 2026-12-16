using Microsoft.AspNetCore.Mvc;
using PizzariaByte.Regras;

namespace PizzariaByte.Api.Controllers;

// Item que não existe: 404 com uma mensagem clara.
[ApiController]
[Route("api/[controller]")]
public class CardapioController : ControllerBase
{
    readonly ILogger<CardapioController> _log;

    public CardapioController(
        ILogger<CardapioController> log)
    {
        _log = log;
    }

    // GET api/cardapio/calabresa
    [HttpGet("{item}")]
    public IActionResult BuscarPreco(string item)
    {
        if (!Cardapio.Existe(item))
        {
            // S10, aula 1. Resposta da prática. O
            // cliente digitar errado é esperado:
            // Information, e não Warning.
            _log.LogInformation(
                "Item fora do cardápio: {Item}", item);
            return NotFound(new
            {
                erro = $"Item não existe no cardápio: {item}"
            });
        }

        decimal preco = Cardapio.BuscarPreco(item);
        return Ok(new { item, preco });
    }
}
