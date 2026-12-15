using PizzariaByte.Regras;

namespace PizzariaByte.Testes;

// S09, aula 1. Builder e Prototype.
public class PedidoBuilderTestes
{
    [Fact]
    public void Builder_monta_o_pedido_da_semana()
    {
        Pedido pedido = new PedidoBuilder()
            .Com("calabresa", 2)
            .Com("refri")
            .ComCupom("BYTE10")
            .ParaEntrega(hora: 20)
            .Montar();

        Assert.Equal(95.20m, Caixa.FecharPedido(pedido));
    }

    [Fact]
    public void Builder_sem_hora_nao_monta()
    {
        var builder = new PedidoBuilder().Com("refri");

        Assert.Throws<PedidoInvalidoException>(
            () => builder.Montar());
    }

    [Fact]
    public void Clonar_nao_mexe_no_original()
    {
        Pedido original = new PedidoBuilder()
            .Com("calabresa")
            .ParaRetirada(hora: 19)
            .Montar();

        Pedido copia = original.Clonar();
        copia.Itens.Add("refri");

        Assert.Single(original.Itens);
    }

    // Regras novas do builder (S09): rejeita o que
    // antes passava. Hora de 0 a 23.
    [Theory]
    [InlineData(-1)]
    [InlineData(24)]
    [InlineData(25)]
    public void Builder_recusa_hora_fora_de_0_a_23(
        int hora)
    {
        var builder = new PedidoBuilder()
            .Com("refri").ParaRetirada(hora);

        Assert.Throws<PedidoInvalidoException>(
            () => builder.Montar());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(23)]
    public void Builder_aceita_as_horas_do_limite(
        int hora)
    {
        Pedido pedido = new PedidoBuilder()
            .Com("refri").ParaRetirada(hora).Montar();

        Assert.Equal(hora, pedido.Hora);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    public void Builder_recusa_quantidade_menor_que_1(
        int quantidade)
    {
        var builder = new PedidoBuilder();

        Assert.Throws<PedidoInvalidoException>(
            () => builder.Com("refri", quantidade));
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData(null)]
    public void Builder_recusa_item_vazio(string item)
    {
        var builder = new PedidoBuilder();

        Assert.Throws<PedidoInvalidoException>(
            () => builder.Com(item));
    }

    [Fact]
    public void Reusar_o_builder_nao_muda_o_pedido_montado()
    {
        var builder = new PedidoBuilder()
            .Com("calabresa").ParaRetirada(hora: 19);
        Pedido primeiro = builder.Montar();

        builder.Com("refri");

        Assert.Single(primeiro.Itens);
    }
}
