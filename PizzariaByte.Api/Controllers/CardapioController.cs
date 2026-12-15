using Microsoft.AspNetCore.Mvc;
using PizzariaByte.Regras;

namespace PizzariaByte.Api.Controllers;

// Item que não existe: 404 com uma mensagem clara.
[ApiController]
[Route("api/[controller]")]
public class CardapioController : ControllerBase
{
    // MINIATIVIDADE DE LOG. Receba um
    // ILogger<CardapioController> pelo construtor.

    // GET api/cardapio/calabresa
    [HttpGet("{item}")]
    public IActionResult BuscarPreco(string item)
    {
        if (!Cardapio.Existe(item))
        {
            // MINIATIVIDADE DE LOG. Registre que o item
            // não existe, com o {Item}. Qual nível? Por quê?
            return NotFound(new
            {
                erro = $"Item não existe no cardápio: {item}"
            });
        }

        decimal preco = Cardapio.BuscarPreco(item);
        return Ok(new { item, preco });
    }
}
