using PizzariaByte.Regras;

namespace PizzariaByte.Testes;

// S09, aula 3. Liskov: toda forma de entrega cumpre o
// mesmo contrato. Para hora de 0 a 23, devolve zero ou
// mais e não lança exceção. Forma nova? Mais uma linha.
public class ContratoDaEntregaTestes
{
    static IFormaDeEntrega Criar(string nome)
    {
        return nome switch
        {
            "propria" => new EntregaPropria(),
            "retirada" => new Retirada(),
            "parceiro" =>
                new EntregaPeloParceiro(new RotaVelozSdk()),
            "chuva" => new ComChuva(new EntregaPropria()),
            _ => throw new ArgumentException(nome),
        };
    }

    [Theory]
    [InlineData("propria")]
    [InlineData("retirada")]
    [InlineData("parceiro")]
    [InlineData("chuva")]
    public void Cumpre_o_contrato(string nome)
    {
        IFormaDeEntrega forma = Criar(nome);
        decimal[] subtotais = { 0m, 49.99m, 100m, 150m, 300m };

        for (int hora = 0; hora <= 23; hora++)
            foreach (decimal subtotal in subtotais)
                Assert.True(
                    forma.CalcularTaxa(subtotal, hora) >= 0);
    }
}
