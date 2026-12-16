using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using PizzariaByte.Api.Opcoes;

namespace PizzariaByte.Api.Saude;

// S10, aula 1. Resposta do desafio. Um critério
// crítico: com a loja em manutenção, a API está viva,
// mas não está pronta para receber pedidos.
public class ManutencaoHealthCheck : IHealthCheck
{
    readonly LojaOpcoes _loja;

    public ManutencaoHealthCheck(
        IOptions<LojaOpcoes> loja)
    {
        _loja = loja.Value;
    }

    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext contexto,
        CancellationToken cancelar = default)
    {
        HealthCheckResult resultado = _loja.EmManutencao
            ? HealthCheckResult.Unhealthy(
                "Loja em manutenção")
            : HealthCheckResult.Healthy(
                "Loja atendendo");
        return Task.FromResult(resultado);
    }
}
