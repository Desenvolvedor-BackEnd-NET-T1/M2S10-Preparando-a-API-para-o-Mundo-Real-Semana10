namespace PizzariaByte.Regras;

// Aula 2. A taxa de entrega, fácil de testar: tudo o que a
// conta precisa chega pelos parâmetros, e o resultado volta
// no return (nada de relógio do computador nem de tela).
public static class Entrega
{
    public const decimal MinimoEntregaGratis = 100m;
    public const int HoraDaTaxaNoturna = 22;
    public const decimal TaxaNoturna = 12m;
    public const decimal TaxaNormal = 7m;

    /// <summary>
    /// Calcula a taxa de entrega do pedido.
    /// </summary>
    /// <param name="subtotal">Valor dos itens, já
    /// com o desconto.</param>
    /// <param name="hora">Hora do pedido, de 0 a 23.</param>
    /// <returns>A taxa em reais. Zero a partir de
    /// R$ 100.</returns>
    public static decimal CalcularTaxa(decimal subtotal,
        int hora)
    {
        if (subtotal >= MinimoEntregaGratis)
            return 0;
        if (hora >= HoraDaTaxaNoturna)
            return TaxaNoturna;
        return TaxaNormal;
    }
}
