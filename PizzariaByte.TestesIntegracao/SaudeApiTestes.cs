using System.Net;
using Microsoft.AspNetCore.Hosting;

namespace PizzariaByte.TestesIntegracao;

// S10, aula 3. Os health checks da aula 1.
public class SaudeApiTestes
{
    [Fact]
    public async Task Tudo_ligado_o_pronto_responde_200()
    {
        using var api = new ApiDeTeste();
        var cliente = api.CreateClient();

        var resposta = await cliente.GetAsync("/health/pronto");

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
    }

    [Fact]
    public async Task Em_manutencao_pronto_503_e_vivo_200()
    {
        // Uma configuração só para este teste
        using var api = new ApiDeTeste();
        var cliente = api.WithWebHostBuilder(b =>
            b.UseSetting("Loja:EmManutencao", "true"))
            .CreateClient();

        var pronto = await cliente.GetAsync("/health/pronto");
        var vivo = await cliente.GetAsync("/health/vivo");

        Assert.Equal(HttpStatusCode.ServiceUnavailable,
            pronto.StatusCode);
        Assert.Equal(HttpStatusCode.OK, vivo.StatusCode);
    }
}
