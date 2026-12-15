using PizzariaByte.Regras;

namespace PizzariaByte.Testes;

// S09, aula 3. O catálogo procura pelo Codigo
// de cada cupom que recebeu.
public class CatalogoDeCuponsTestes
{
    static CatalogoDeCupons Criar()
    {
        return new CatalogoDeCupons(new ICupom[]
            { new CupomDezPorCento(), new CupomMenosCinco() });
    }

    [Theory]
    [InlineData("BYTE10", typeof(CupomDezPorCento))]
    [InlineData("byte10", typeof(CupomDezPorCento))]
    [InlineData("MENOS5", typeof(CupomMenosCinco))]
    [InlineData("PIZZA50", typeof(SemCupom))]
    [InlineData("", typeof(SemCupom))]
    [InlineData(null, typeof(SemCupom))]
    public void Encontra_o_cupom_pelo_codigo(string codigo,
        Type esperado)
    {
        Assert.IsType(esperado, Criar().Buscar(codigo));
    }

    [Fact]
    public void Catalogo_vazio_devolve_sem_cupom()
    {
        var vazio = new CatalogoDeCupons(new ICupom[0]);

        Assert.IsType<SemCupom>(vazio.Buscar("BYTE10"));
    }
}
