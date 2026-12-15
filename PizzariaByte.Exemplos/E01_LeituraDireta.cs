using Microsoft.Extensions.Hosting;

// S10, aula 1. Ler a configuração direto, pela chave
// em texto. Funciona, mas tem três problemas.
// dotnet run -- leitura
// dotnet run -- leitura --Loja:TempoDeEntregaMinutos="40 min"
public static class E01_LeituraDireta
{
    public static void Rodar(string[] args)
    {
        var builder = Host.CreateApplicationBuilder(args);
        var config = builder.Configuration;

        // chave que não existe: o indexador devolve null (por isso o string?)
        string? nome = config["Loja:Nome"];
        string? errado = config["Loja:Nmoe"];
        string? tempo = config["Loja:TempoDeEntregaMinutos"];

        Console.WriteLine($"Nome: {nome}");
        // null dentro de $"..." vira nada: aparece [] na tela
        Console.WriteLine($"Chave errada: [{errado}]");
        Console.WriteLine($"errado is null: {errado is null}");
        Console.WriteLine($"Tempo (texto): {tempo}");

        // ?? "": se a chave faltar, vira texto vazio e o Parse falha
        int minutos = int.Parse(tempo ?? "");
        Console.WriteLine($"Tempo + 10: {minutos + 10}");
    }
}
