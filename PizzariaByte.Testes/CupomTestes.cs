using PizzariaByte.Regras;

namespace PizzariaByte.Testes;

// Aula 2. Prática: os testes do cupom.
public class CupomTestes
{
    [Fact]
    public void Cupom_BYTE10_da_10_por_cento()
    {
        decimal valor = Cupom.Aplicar(100m, "BYTE10");

        Assert.Equal(90m, valor);
    }

    [Fact]
    public void Cupom_desconhecido_nao_da_desconto()
    {
        decimal valor = Cupom.Aplicar(100m, "PIZZA50");

        Assert.Equal(100m, valor);
    }

    // Desafio: o cliente digitou em minúsculas
    [Fact]
    public void Cupom_em_minusculas_tambem_vale()
    {
        decimal valor = Cupom.Aplicar(100m, "byte10");

        Assert.Equal(90m, valor);
    }
}
