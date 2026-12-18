using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace PizzariaByte.TestesIntegracao;

// S10, aula 3. Cache, resiliência e plano B, sem
// depender da MotoByte de verdade. Cada teste cria a
// sua API: o cache e o disjuntor começam do zero.
public class FreteApiTestes
{
    [Fact]
    public async Task MotoByte_ligada_responde_o_frete_dela()
    {
        using var api = new ApiDeTeste();
        var cliente = api.CreateClient();

        var frete = await cliente
            .GetFromJsonAsync<JsonElement>("/api/frete/88010000");

        Assert.Equal("MotoByte",
            frete.GetProperty("entregador").GetString());
        Assert.Equal(5.00m, frete.GetProperty("valor").GetDecimal());
    }

    [Fact]
    public async Task Mesmo_CEP_duas_vezes_chama_a_MotoByte_uma_vez()
    {
        using var api = new ApiDeTeste();
        var cliente = api.CreateClient();

        await cliente.GetAsync("/api/frete/88010000");
        await cliente.GetAsync("/api/frete/88010000");

        Assert.Equal(1, api.MotoByte.Chamadas);
    }

    [Fact]
    public async Task MotoByte_instavel_ainda_responde_200()
    {
        using var api = new ApiDeTeste();
        api.MotoByte.Modo = ModoDaMotoByte.Instavel;
        var cliente = api.CreateClient();

        var resposta = await cliente.GetAsync("/api/frete/88010000");

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        Assert.Equal(3, api.MotoByte.Chamadas);
    }

    [Fact]
    public async Task MotoByte_desligada_usa_o_motoboy_proprio()
    {
        using var api = new ApiDeTeste();
        api.MotoByte.Modo = ModoDaMotoByte.Desligada;
        var cliente = api.CreateClient();

        var frete = await cliente
            .GetFromJsonAsync<JsonElement>("/api/frete/88010000");

        Assert.Equal("Motoboy próprio",
            frete.GetProperty("entregador").GetString());
    }
}
