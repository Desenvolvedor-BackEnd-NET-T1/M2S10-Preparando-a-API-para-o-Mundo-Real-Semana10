namespace PizzariaByte.Regras;

// S09, aula 3. O Caixa refatorado: depende de contratos
// (ICatalogoDeCupons e IFormaDeEntrega), que chegam pelo
// construtor. Quem escolhe as classes concretas é o
// Program.cs da API (ou o teste).
// Regra nova da sexta: a hora é conferida aqui, no
// domínio, e vale para qualquer jeito de criar o Pedido.
public class CaixaService
{
    public const int PrimeiraHora = 0;
    public const int UltimaHora = 23;

    readonly ICatalogoDeCupons _cupons;
    readonly IFormaDeEntrega _entrega;

    public CaixaService(ICatalogoDeCupons cupons,
        IFormaDeEntrega entrega)
    {
        _cupons = cupons;
        _entrega = entrega;
    }

    public decimal FecharPedido(Pedido pedido)
    {
        Conferir(pedido);

        decimal total = SomarItens(pedido.Itens);
        ICupom cupom = _cupons.Buscar(pedido.Cupom);
        total = cupom.Aplicar(total);
        if (pedido.EhEntrega)
            total += _entrega.CalcularTaxa(total,
                pedido.Hora);
        return total;
    }

    static void Conferir(Pedido pedido)
    {
        if (pedido.Itens.Count == 0)
            throw new PedidoInvalidoException(
                "O pedido não tem itens.");
        if (pedido.Hora < PrimeiraHora
            || pedido.Hora > UltimaHora)
            throw new PedidoInvalidoException(
                $"Hora inválida: {pedido.Hora}");
    }

    static decimal SomarItens(List<string> itens)
    {
        decimal soma = 0;
        foreach (string item in itens)
            soma += Cardapio.BuscarPreco(item);
        return soma;
    }
}
