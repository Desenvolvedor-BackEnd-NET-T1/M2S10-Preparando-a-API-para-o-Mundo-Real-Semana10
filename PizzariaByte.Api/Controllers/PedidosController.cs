using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using PizzariaByte.Regras;

namespace PizzariaByte.Api.Controllers;

// Pedido que quebra uma regra do negócio: 400,
// com a mensagem (escrita para o cliente ler).
// Qualquer outra exceção é falha nossa: 500, sem detalhes.
[ApiController]
[Route("api/[controller]")]
public class PedidosController : ControllerBase
{
    readonly ContadorDePedidos _contador;
    readonly CaixaService _caixa;
    readonly ILogger<PedidosController> _log;

    // S10, aula 1. O contêiner também entrega o
    // ILogger: quem registra o que aconteceu.
    public PedidosController(
        ContadorDePedidos contador, CaixaService caixa,
        ILogger<PedidosController> log)
    {
        _contador = contador;
        _caixa = caixa;
        _log = log;
    }

    // POST api/pedidos/sem-tratamento
    // A exceção escapa e a API responde 500
    [HttpPost("sem-tratamento")]
    public IActionResult FecharSemTratamento(Pedido pedido)
    {
        decimal total = _caixa.FecharPedido(pedido);
        return Ok(new { total });
    }

    // POST api/pedidos
    // S10, aula 2. No máximo N pedidos por janela.
    [HttpPost]
    [EnableRateLimiting("pedidos")]
    public IActionResult Fechar(Pedido pedido)
    {
        _log.LogDebug(
            "Pedido recebido com {Quantidade} itens",
            pedido.Itens.Count);
        try
        {
            decimal total = _caixa.FecharPedido(pedido);
            int numero = _contador.Proximo();
            _log.LogInformation(
                "Pedido {Numero} fechado: R$ {Total}",
                numero, total);
            return Ok(new { numero, total });
        }
        catch (PedidoInvalidoException erro)
        {
            // recusar é o esperado: Information
            _log.LogInformation(
                "Pedido recusado: {Motivo}", erro.Message);
            return BadRequest(new { erro = erro.Message });
        }
    }
}
