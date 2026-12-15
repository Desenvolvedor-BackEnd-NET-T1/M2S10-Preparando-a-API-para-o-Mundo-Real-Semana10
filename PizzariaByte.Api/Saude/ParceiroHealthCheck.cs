using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using PizzariaByte.Api.Opcoes;

namespace PizzariaByte.Api.Saude;

// S10, aula 1. Pergunta ao parceiro de entregas se
// ele está respondendo. O parceiro é opcional: sem
// ele, a entrega própria continua. Por isso, quando
// ele falha, a API fica Degraded (e não Unhealthy).
public class ParceiroHealthCheck : IHealthCheck
{
    readonly HttpClient _http;
    readonly ParceiroOpcoes _parceiro;

    public ParceiroHealthCheck(HttpClient http,
        IOptions<ParceiroOpcoes> parceiro)
    {
        _http = http;
        _parceiro = parceiro.Value;
    }

    public async Task<HealthCheckResult>
        CheckHealthAsync(HealthCheckContext contexto,
            CancellationToken cancelar = default)
    {
        string nome = _parceiro.Nome;
        try
        {
            var resposta = await _http.GetAsync(
                _parceiro.UrlBase, cancelar);
            if (resposta.IsSuccessStatusCode)
                return HealthCheckResult.Healthy(
                    $"{nome} respondeu");
            return HealthCheckResult.Degraded(
                $"{nome} respondeu {(int)resposta.StatusCode}");
        }
        catch (HttpRequestException erro)
        {
            // não conectou: desligado, endereço errado
            return HealthCheckResult.Degraded(
                $"{nome} não respondeu", erro);
        }
        catch (TaskCanceledException erro)
            when (!cancelar.IsCancellationRequested)
        {
            // passou dos 2 segundos do HttpClient
            return HealthCheckResult.Degraded(
                $"{nome} demorou demais", erro);
        }
        // Outras exceções (e o cancelamento pedido por
        // quem chamou) não são engolidas: o ASP.NET
        // registra e responde Unhealthy.
    }
}
