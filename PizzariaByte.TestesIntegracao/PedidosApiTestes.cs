using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace PizzariaByte.TestesIntegracao;

// S10, aula 3. O pedido de ponta a ponta: controller,
// injeção de dependência, Caixa, cupom e entrega.
public class PedidosApiTestes : IClassFixture<ApiDeTeste>
{
    readonly HttpClient _cliente;

    public PedidosApiTestes(ApiDeTeste api)
    {
        _cliente = api.CreateClient();
    }

    [Fact]
    public async Task Pedido_certo_responde_200_com_o_total()
    {
        var pedido = new
        {
            itens = new[] { "calabresa", "calabresa", "refri" },
            cupom = "BYTE10", ehEntrega = true, hora = 20,
        };

        var resposta = await _cliente.PostAsJsonAsync(
            "/api/pedidos", pedido);

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        var corpo = await resposta.Content
            .ReadFromJsonAsync<JsonElement>();
        Assert.Equal(95.20m, corpo.GetProperty("total").GetDecimal());
    }

    [Fact]
    public async Task Pedido_vazio_responde_400()
    {
        var pedido = new
        {
            itens = new string[0],
            cupom = "", ehEntrega = false, hora = 20,
        };

        var resposta = await _cliente.PostAsJsonAsync(
            "/api/pedidos", pedido);

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
    }
}
