namespace PizzariaByte.Regras;

// S09, aula 1. Prática 1: NATAL15, 15% em pedidos
// a partir de R$ 50.
public class CupomNatal : ICupom
{
    const decimal Desconto = 0.15m;
    const decimal PedidoMinimo = 50m;

    public string Codigo => "NATAL15";

    public decimal Aplicar(decimal subtotal)
    {
        if (subtotal < PedidoMinimo)
            return subtotal;
        return subtotal * (1 - Desconto);
    }
}
