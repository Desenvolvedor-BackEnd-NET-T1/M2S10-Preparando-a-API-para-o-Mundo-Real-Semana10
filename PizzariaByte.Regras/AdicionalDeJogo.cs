namespace PizzariaByte.Regras;

// S09, aula 3. Prática 3, passo 2 (resposta):
// noite de final de campeonato, 30% a mais.
// Regra nova: classe nova, com teste novo.
public class AdicionalDeJogo : IAdicionalDaNoite
{
    const decimal Percentual = 0.30m;

    public decimal Calcular(decimal totalDasEntregas)
    {
        return totalDasEntregas * Percentual;
    }
}
