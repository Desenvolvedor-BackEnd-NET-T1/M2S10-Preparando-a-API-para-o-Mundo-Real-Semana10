using PizzariaByte.Regras;

namespace PizzariaByte.Testes;

// S09, aula 3. Prática 3: o adicional da noite.
// Entregas de 2 km (R$ 5) e 5 km (R$ 8): R$ 13.
public class MotoboyAdicionalTestes
{
    static List<int> DuasEntregas() => new() { 2, 5 };

    [Fact]
    public void Sem_adicional_paga_13()
    {
        decimal total = Motoboy.CalcularPagamentoDaNoite(
            DuasEntregas(), new SemAdicional());

        Assert.Equal(13m, total);
    }

    [Fact]
    public void Chuva_paga_20_por_cento_a_mais()
    {
        decimal total = Motoboy.CalcularPagamentoDaNoite(
            DuasEntregas(), new AdicionalDeChuva());

        Assert.Equal(15.6m, total);
    }

    [Fact]
    public void Noite_sem_entregas_paga_zero()
    {
        decimal total = Motoboy.CalcularPagamentoDaNoite(
            new List<int>(), new AdicionalDeChuva());

        Assert.Equal(0m, total);
    }

    // Passo 2: regra nova
    [Fact]
    public void Jogo_paga_30_por_cento_a_mais()
    {
        decimal total = Motoboy.CalcularPagamentoDaNoite(
            DuasEntregas(), new AdicionalDeJogo());

        Assert.Equal(16.9m, total);
    }
}
