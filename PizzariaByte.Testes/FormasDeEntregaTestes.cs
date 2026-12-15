using PizzariaByte.Regras;

namespace PizzariaByte.Testes;

// S09, aula 2. Strategy, Adapter e Decorator.
public class FormasDeEntregaTestes
{
    static Pedido PedidoDaSemana()
    {
        var itens = new List<string>
            { "calabresa", "calabresa", "refri" };
        return new Pedido(itens, "BYTE10",
            EhEntrega: true, Hora: 20);
    }

    // Strategy: o Caixa recebe a forma de entrega
    [Fact]
    public void Retirada_nao_paga_taxa()
    {
        decimal total = Caixa.FecharPedido(
            PedidoDaSemana(), new Retirada());

        Assert.Equal(88.20m, total);
    }

    [Fact]
    public void Motoboy_proprio_continua_95_20()
    {
        decimal total = Caixa.FecharPedido(
            PedidoDaSemana(), new EntregaPropria());

        Assert.Equal(95.20m, total);
    }

    // Adapter: as conversões de ida e de volta
    [Theory]
    [InlineData(17, 6.00)]   // ainda é DIA
    [InlineData(18, 9.00)]   // já é NOITE
    public void Parceiro_cobra_pelo_periodo(int hora,
        decimal esperado)
    {
        var parceiro =
            new EntregaPeloParceiro(new RotaVelozSdk());

        Assert.Equal(esperado,
            parceiro.CalcularTaxa(50m, hora));
    }

    [Theory]
    [InlineData(149.99, 9.00)]
    [InlineData(150.00, 0.00)]  // grátis no parceiro
    public void Parceiro_e_gratis_a_partir_de_150(
        decimal subtotal, decimal esperado)
    {
        var parceiro =
            new EntregaPeloParceiro(new RotaVelozSdk());

        Assert.Equal(esperado,
            parceiro.CalcularTaxa(subtotal, 20));
    }

    [Fact]
    public void Pedido_da_semana_pelo_parceiro()
    {
        var parceiro =
            new EntregaPeloParceiro(new RotaVelozSdk());

        decimal total = Caixa.FecharPedido(
            PedidoDaSemana(), parceiro);

        Assert.Equal(97.20m, total);
    }

    // Decorator: a chuva soma R$ 3 a qualquer entrega
    [Fact]
    public void Chuva_soma_3_na_taxa_do_motoboy()
    {
        var forma = new ComChuva(new EntregaPropria());

        Assert.Equal(10m, forma.CalcularTaxa(50m, 20));
    }

    // Decisão do negócio: na chuva, nada é grátis
    [Fact]
    public void Chuva_cobra_3_mesmo_na_entrega_gratis()
    {
        var forma = new ComChuva(new EntregaPropria());

        Assert.Equal(3m, forma.CalcularTaxa(100m, 20));
    }

    [Fact]
    public void Chuva_tambem_embrulha_o_parceiro()
    {
        var forma = new ComChuva(
            new EntregaPeloParceiro(new RotaVelozSdk()));

        Assert.Equal(12m, forma.CalcularTaxa(50m, 18));
        Assert.Equal("RotaVeloz + chuva", forma.Nome);
    }
}
