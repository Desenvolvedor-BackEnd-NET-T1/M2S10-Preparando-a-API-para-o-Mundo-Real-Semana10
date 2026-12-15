using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

// S10, aula 1. O mesmo registro de dois jeitos, com a
// saída em JSON para ver o que cada um guarda.
// dotnet run -- log
public static class E02_LogEstruturado
{
    public static void Rodar(string[] args)
    {
        var builder = Host.CreateApplicationBuilder(args);
        builder.Logging.ClearProviders();
        builder.Logging.AddJsonConsole(o =>
            o.JsonWriterOptions = new() { Indented = true });

        using IHost host = builder.Build();
        var log = host.Services
            .GetRequiredService<ILogger<Program>>();

        int numero = 7;
        decimal total = 120m;

        // 1. texto montado antes (interpolação)
        log.LogInformation(
            $"Pedido {numero} fechado: R$ {total}");

        // 2. modelo com campos (log estruturado)
        log.LogInformation(
            "Pedido {Numero} fechado: R$ {Total}",
            numero, total);
    }
}
