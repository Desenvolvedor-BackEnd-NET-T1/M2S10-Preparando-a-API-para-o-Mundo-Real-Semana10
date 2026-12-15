using PizzariaByte.Regras;

namespace PizzariaByte.Testes;

// S09, aula 1. Prática 1: o cupom NATAL15.
// Os testes pedem o cupom à fábrica, como o Caixa.
public class CupomNatalTestes
{
    [Fact]
    public void Natal15_da_15_por_cento()
    {
        ICupom cupom = CupomFabrica.Criar("NATAL15");

        Assert.Equal(85m, cupom.Aplicar(100m));
    }

    [Fact]
    public void Natal15_abaixo_de_50_nao_da_desconto()
    {
        ICupom cupom = CupomFabrica.Criar("NATAL15");

        Assert.Equal(49.99m, cupom.Aplicar(49.99m));
    }

    [Fact]
    public void Natal15_vale_a_partir_de_50_exatos()
    {
        ICupom cupom = CupomFabrica.Criar("NATAL15");

        Assert.Equal(42.50m, cupom.Aplicar(50m));
    }

    [Fact]
    public void Natal15_em_minusculas_tambem_vale()
    {
        ICupom cupom = CupomFabrica.Criar("natal15");

        Assert.Equal(85m, cupom.Aplicar(100m));
    }
}
