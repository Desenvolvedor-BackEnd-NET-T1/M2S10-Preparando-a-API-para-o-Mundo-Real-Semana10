using Microsoft.Extensions.Http.Resilience;
using Polly;

namespace PizzariaByte.Api.Servicos;

// S10, aula 2. O que fazer quando a MotoByte falha.
// As estratégias rodam na ordem em que são somadas:
// a de fora envolve as de dentro.
public static class ResilienciaDaMotoByte
{
    public static void Configurar(
        ResiliencePipelineBuilder<HttpResponseMessage> p)
    {
        // 1. Falhou? Tenta de novo, até 2 vezes, com
        // uma espera que cresce (e um pouco de sorteio)
        p.AddRetry(new HttpRetryStrategyOptions
        {
            MaxRetryAttempts = 2,
            Delay = TimeSpan.FromMilliseconds(300),
            BackoffType = DelayBackoffType.Exponential,
            UseJitter = true,
        });

        // 2. Quase tudo falhando? Para de chamar por
        // 15 segundos e responde na hora (disjuntor)
        p.AddCircuitBreaker(
            new HttpCircuitBreakerStrategyOptions
            {
                FailureRatio = 0.9,
                MinimumThroughput = 6,
                SamplingDuration = TimeSpan.FromSeconds(30),
                BreakDuration = TimeSpan.FromSeconds(15),
            });

        // 3. Cada tentativa tem no máximo 2 segundos
        p.AddTimeout(TimeSpan.FromSeconds(2));
    }
}
