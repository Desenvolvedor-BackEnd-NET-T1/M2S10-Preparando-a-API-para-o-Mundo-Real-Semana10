using PizzariaByte.Regras;

namespace PizzariaByte.Testes;

// S09, aula 1. A fábrica entrega a classe certa
// para cada código digitado.
public class CupomFabricaTestes
{
    [Theory]
    [InlineData("BYTE10", typeof(CupomDezPorCento))]
    [InlineData("menos5", typeof(CupomMenosCinco))]
    [InlineData("PIZZA50", typeof(SemCupom))]
    [InlineData(null, typeof(SemCupom))]
    public void Fabrica_cria_a_classe_certa(
        string codigo, Type esperado)
    {
        ICupom cupom = CupomFabrica.Criar(codigo);

        Assert.IsType(esperado, cupom);
    }

    [Theory]
    [InlineData(100, 95)]
    [InlineData(30, 25)]       // o limite: 30 já vale
    [InlineData(29.99, 29.99)]
    public void Menos5_so_a_partir_de_30(
        decimal subtotal, decimal esperado)
    {
        ICupom cupom = CupomFabrica.Criar("MENOS5");

        Assert.Equal(esperado, cupom.Aplicar(subtotal));
    }
}
