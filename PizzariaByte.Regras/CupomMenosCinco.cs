namespace PizzariaByte.Regras;

// S09, aula 1. MENOS5: R$ 5 a menos, em pedidos
// a partir de R$ 30.
public class CupomMenosCinco : ICupom
{
    const decimal Abatimento = 5m;
    const decimal PedidoMinimo = 30m;

    public string Codigo => "MENOS5";

    public decimal Aplicar(decimal subtotal)
    {
        if (subtotal < PedidoMinimo)
            return subtotal;
        return subtotal - Abatimento;
    }
}
