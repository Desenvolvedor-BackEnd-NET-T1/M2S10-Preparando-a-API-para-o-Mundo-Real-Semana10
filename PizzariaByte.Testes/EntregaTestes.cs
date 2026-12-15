using PizzariaByte.Regras;

namespace PizzariaByte.Testes;

// Aula 2. Os primeiros testes: a taxa de entrega.
// Rode com: dotnet test
public class EntregaTestes
{
    [Fact]
    public void Pedido_de_100_reais_tem_entrega_gratis()
    {
        // Arrange: prepara os dados
        decimal subtotal = 100m;
        int hora = 20;

        // Act: chama o método testado
        decimal taxa = Entrega.CalcularTaxa(subtotal, hora);

        // Assert: confere o resultado
        Assert.Equal(0m, taxa);
    }

    [Fact]
    public void Depois_das_22h_a_taxa_e_12()
    {
        decimal taxa = Entrega.CalcularTaxa(50m, 22);

        Assert.Equal(12m, taxa);
    }

    [Fact]
    public void Antes_das_22h_a_taxa_e_7()
    {
        decimal taxa = Entrega.CalcularTaxa(50m, 21);

        Assert.Equal(7m, taxa);
    }

    // Vários casos no mesmo teste: cada InlineData
    // vira uma execução (subtotal, hora, taxa esperada)
    [Theory]
    [InlineData(99, 21, 7)]
    [InlineData(99, 22, 12)]
    [InlineData(100, 23, 0)]
    public void Taxa_de_entrega(decimal subtotal,
        int hora, decimal esperada)
    {
        decimal taxa = Entrega.CalcularTaxa(subtotal, hora);

        Assert.Equal(esperada, taxa);
    }
}
