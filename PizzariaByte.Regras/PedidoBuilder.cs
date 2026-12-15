namespace PizzariaByte.Regras;

// S09, aula 1. Builder: monta o Pedido passo a
// passo, com nomes que se leem, e confere tudo
// antes de entregar o Pedido.
//
// Atenção: estas conferências são uma regra NOVA
// (antes, hora 25 passava). E só protegem quem
// monta pelo builder: new Pedido(...), with e a
// API continuam aceitando hora 25. Etapa
// intermediária: na sexta (aula 3), a regra vai
// para o domínio.
public class PedidoBuilder
{
    const int PrimeiraHora = 0;
    const int UltimaHora = 23;

    readonly List<string> _itens = new();
    string _cupom = "";
    bool _ehEntrega;
    int? _hora; // null: ninguém informou a hora

    public PedidoBuilder Com(string item,
        int quantidade = 1)
    {
        if (string.IsNullOrWhiteSpace(item))
            throw new PedidoInvalidoException(
                "Informe o item.");
        if (quantidade < 1)
            throw new PedidoInvalidoException(
                $"Quantidade inválida: {quantidade}");

        for (int i = 0; i < quantidade; i++)
            _itens.Add(item);
        return this;
    }

    public PedidoBuilder ComCupom(string cupom)
    {
        _cupom = cupom;
        return this;
    }

    public PedidoBuilder ParaEntrega(int hora)
    {
        _ehEntrega = true;
        _hora = hora;
        return this;
    }

    public PedidoBuilder ParaRetirada(int hora)
    {
        _ehEntrega = false;
        _hora = hora;
        return this;
    }

    public Pedido Montar()
    {
        if (_itens.Count == 0)
            throw new PedidoInvalidoException(
                "O pedido não tem itens.");
        if (_hora is null)
            throw new PedidoInvalidoException(
                "Informe a hora do pedido.");
        if (_hora < PrimeiraHora || _hora > UltimaHora)
            throw new PedidoInvalidoException(
                $"Hora inválida: {_hora}");

        // Lista nova: mexer no builder depois não
        // muda o pedido já montado
        var itens = new List<string>(_itens);
        return new Pedido(itens, _cupom,
            _ehEntrega, _hora.Value);
    }
}
