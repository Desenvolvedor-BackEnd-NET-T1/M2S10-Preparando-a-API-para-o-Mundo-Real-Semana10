namespace PizzariaByte.Regras;

// S09, aula 2. Prática 2 (resposta): no feriado,
// a taxa da entrega embrulhada vale o dobro.
// Entrega grátis continua grátis (0 x 2 = 0).
public class ComFeriado : IFormaDeEntrega
{
    const decimal Multiplicador = 2m;

    readonly IFormaDeEntrega _original;

    public ComFeriado(IFormaDeEntrega original)
    {
        _original = original;
    }

    public string Nome => _original.Nome + " + feriado";

    public decimal CalcularTaxa(decimal subtotal,
        int hora)
    {
        decimal taxa =
            _original.CalcularTaxa(subtotal, hora);
        return taxa * Multiplicador;
    }
}
