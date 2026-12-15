namespace PizzariaByte.Regras;

// S09, aula 3. Prática 3, passo 1 (resposta):
// noite com chuva, 20% a mais. A regra saiu do
// Motoboy e veio para cá, sem mudar o valor.
public class AdicionalDeChuva : IAdicionalDaNoite
{
    const decimal Percentual = 0.20m;

    public decimal Calcular(decimal totalDasEntregas)
    {
        return totalDasEntregas * Percentual;
    }
}
