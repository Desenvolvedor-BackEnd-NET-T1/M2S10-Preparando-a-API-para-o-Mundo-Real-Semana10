using PizzariaByte.Regras;

namespace PizzariaByte.Testes;

// Aula 3. Os testes do código herdado, depois de limpo.
// Refatoração: o pedido válido continua dando o mesmo
// valor da aula 1. Os outros três testam o que mudou
// de propósito (um bug corrigido e dois erros que
// agora aparecem em vez de cobrar errado).
public class CaixaTestes
{
    [Fact]
    public void Pedido_da_aula_1_continua_95_20()
    {
        var itens = new List<string>
            { "calabresa", "calabresa", "refri" };
        var pedido = new Pedido(itens, "BYTE10",
            EhEntrega: true, Hora: 20);

        decimal total = Caixa.FecharPedido(pedido);

        Assert.Equal(95.20m, total);
    }

    // Correção de bug: no Calc, "Calabresa" saía de graça
    [Fact]
    public void Calabresa_com_maiuscula_custa_o_mesmo()
    {
        var itens = new List<string>
            { "Calabresa", "calabresa", "refri" };
        var pedido = new Pedido(itens, "BYTE10",
            EhEntrega: true, Hora: 20);

        Assert.Equal(95.20m, Caixa.FecharPedido(pedido));
    }

    // Mudança combinada: no Calc, o item era ignorado
    [Fact]
    public void Item_que_nao_existe_lanca_excecao()
    {
        var itens = new List<string> { "Calabreza" };
        var pedido = new Pedido(itens, "",
            EhEntrega: false, Hora: 20);

        var erro = Assert.Throws<PedidoInvalidoException>(() =>
            Caixa.FecharPedido(pedido));
        Assert.Contains("Calabreza", erro.Message);
    }

    // Mudança combinada: no Calc, cobrava só a entrega
    [Fact]
    public void Pedido_sem_itens_lanca_excecao()
    {
        var pedido = new Pedido(new List<string>(), "",
            EhEntrega: false, Hora: 20);

        Assert.Throws<PedidoInvalidoException>(() =>
            Caixa.FecharPedido(pedido));
    }
}
