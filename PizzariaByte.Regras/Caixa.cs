namespace PizzariaByte.Regras;

// S08, aula 3. O código herdado da aula 1 (o Calc), limpo.
// S09, aula 2. Facade: quem fecha um pedido chama só o
// Caixa, e ele coordena o Cardapio, o cupom e a forma
// de entrega. O Caixa decide a ordem dos passos; quem
// calcula são as outras classes.
// S09, aula 3. A API passou a usar o CaixaService.
// Este continua para os exemplos e os testes antigos.
public static class Caixa
{
    // Como era: entrega própria ou retirada
    public static decimal FecharPedido(Pedido pedido)
    {
        IFormaDeEntrega forma = pedido.EhEntrega
            ? new EntregaPropria()
            : new Retirada();
        return FecharPedido(pedido, forma);
    }

    // S09, aula 2. Strategy: a forma de entrega
    // chega de fora, já escolhida
    public static decimal FecharPedido(Pedido pedido,
        IFormaDeEntrega forma)
    {
        if (pedido.Itens.Count == 0)
            throw new PedidoInvalidoException(
                "O pedido não tem itens.");

        decimal total = SomarItens(pedido.Itens);
        total = Cupom.Aplicar(total, pedido.Cupom);
        total += forma.CalcularTaxa(total, pedido.Hora);
        return total;
    }

    static decimal SomarItens(List<string> itens)
    {
        decimal soma = 0;
        foreach (string item in itens)
            soma += Cardapio.BuscarPreco(item);
        return soma;
    }
}
