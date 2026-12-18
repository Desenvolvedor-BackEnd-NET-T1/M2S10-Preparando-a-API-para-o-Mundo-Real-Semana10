using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using PizzariaByte.Api.Saude;
using PizzariaByte.Api.Servicos;

namespace PizzariaByte.TestesIntegracao;

// S10, aula 3. A API inteira, rodando na memória, com
// a MotoByte falsa no lugar da de verdade.
public class ApiDeTeste : WebApplicationFactory<Program>
{
    public MotoByteFalsa MotoByte { get; } =
        new MotoByteFalsa();

    protected override void ConfigureWebHost(
        IWebHostBuilder builder)
    {
        // Depois do Program.cs: troca só o que precisa
        builder.ConfigureTestServices(servicos =>
        {
            servicos.AddHttpClient<FreteService>()
                .ConfigurePrimaryHttpMessageHandler(() => MotoByte);
            servicos.AddHttpClient<CepService>()
                .ConfigurePrimaryHttpMessageHandler(() => MotoByte);
            servicos.AddHttpClient<ParceiroHealthCheck>()
                .ConfigurePrimaryHttpMessageHandler(() => MotoByte);
        });
    }
}
