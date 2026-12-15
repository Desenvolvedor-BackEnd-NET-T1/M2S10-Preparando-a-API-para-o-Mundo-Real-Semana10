namespace PizzariaByte.Regras;

// S08, aula 3. Os dados do pedido, juntos num record
// (no código herdado eram quatro parâmetros soltos: l, c, e, h).
public record Pedido(List<string> Itens, string Cupom,
    bool EhEntrega, int Hora)
{
    // S09, aula 1. Prototype: o pedido sabe fazer
    // uma cópia de si mesmo, com uma lista só dela.
    public Pedido Clonar()
    {
        return this with
        {
            Itens = new List<string>(Itens)
        };
    }
}
