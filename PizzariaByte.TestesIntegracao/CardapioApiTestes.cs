using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace PizzariaByte.TestesIntegracao;

// S10, aula 3. O primeiro teste de integração: uma
// requisição de verdade, passando pela API inteira.
public class CardapioApiTestes : IClassFixture<ApiDeTeste>
{
    readonly HttpClient _cliente;

    public CardapioApiTestes(ApiDeTeste api)
    {
        _cliente = api.CreateClient();
    }

    [Fact]
    public async Task Item_que_existe_responde_200_com_o_preco()
    {
        var resposta = await _cliente.GetAsync(
            "/api/cardapio/calabresa");

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        var corpo = await resposta.Content
            .ReadFromJsonAsync<JsonElement>();
        Assert.Equal(45m, corpo.GetProperty("preco").GetDecimal());
    }

    [Fact]
    public async Task Item_que_nao_existe_responde_404()
    {
        var resposta = await _cliente.GetAsync(
            "/api/cardapio/calabreza");

        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
    }
}
