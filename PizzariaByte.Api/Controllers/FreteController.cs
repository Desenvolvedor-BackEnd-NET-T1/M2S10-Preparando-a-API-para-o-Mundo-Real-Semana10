using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using PizzariaByte.Api.Modelos;
using PizzariaByte.Api.Servicos;

namespace PizzariaByte.Api.Controllers;

// S10, aula 2. Quanto custa entregar num CEP.
[ApiController]
[Route("api/[controller]")]
public class FreteController : ControllerBase
{
    readonly FreteService _frete;

    public FreteController(FreteService frete)
    {
        _frete = frete;
    }

    // GET api/frete/88010000
    // Resposta da miniatividade: a política "frete"
    [HttpGet("{cep}")]
    [EnableRateLimiting("frete")]
    public async Task<IActionResult> Cotar(string cep)
    {
        CotacaoDeFrete cotacao =
            await _frete.CotarAsync(cep);
        if (cotacao == null)
            return NotFound(new
            {
                erro = $"CEP fora da área de entrega: {cep}"
            });
        return Ok(cotacao);
    }

    // GET api/frete/88010000/sem-cache
    // Só para comparar: sempre chama a MotoByte
    [HttpGet("{cep}/sem-cache")]
    public async Task<IActionResult> CotarSemCache(
        string cep)
    {
        CotacaoDeFrete cotacao =
            await _frete.CotarSemCacheAsync(cep);
        if (cotacao == null)
            return NotFound(new
            {
                erro = $"CEP fora da área de entrega: {cep}"
            });
        return Ok(cotacao);
    }
}
