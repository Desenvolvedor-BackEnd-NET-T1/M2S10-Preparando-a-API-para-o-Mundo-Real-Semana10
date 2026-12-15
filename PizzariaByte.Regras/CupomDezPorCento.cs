namespace PizzariaByte.Regras;

// S09, aula 1. BYTE10: 10% em qualquer pedido.
public class CupomDezPorCento : ICupom
{
    const decimal Desconto = 0.10m;

    public string Codigo => "BYTE10";

    public decimal Aplicar(decimal subtotal)
    {
        return subtotal * (1 - Desconto);
    }
}
