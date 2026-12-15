using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace PizzariaByte.Api.Saude;

// S10, aula 1. Por padrão, o /health responde só
// uma palavra (Healthy). Aqui ele responde um JSON
// com o resultado de cada verificação.
public static class RespostaDaSaude
{
    public static Task Escrever(HttpContext contexto,
        HealthReport relatorio)
    {
        var resposta = new
        {
            status = relatorio.Status.ToString(),
            verificacoes = relatorio.Entries.Select(
                e => new
                {
                    nome = e.Key,
                    status = e.Value.Status.ToString(),
                    detalhe = e.Value.Description,
                }),
        };
        return contexto.Response
            .WriteAsJsonAsync(resposta);
    }
}
