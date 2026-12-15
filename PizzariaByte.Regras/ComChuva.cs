namespace PizzariaByte.Regras;

// S09, aula 2. Decorator: embrulha qualquer forma de
// entrega e soma o adicional de chuva, sem mexer
// na classe embrulhada. Composição, não herança.
public class ComChuva : IFormaDeEntrega
{
    public const decimal AdicionalDeChuva = 3m;

    readonly IFormaDeEntrega _original;

    public ComChuva(IFormaDeEntrega original)
    {
        _original = original;
    }

    public string Nome => _original.Nome + " + chuva";

    public decimal CalcularTaxa(decimal subtotal,
        int hora)
    {
        decimal taxa =
            _original.CalcularTaxa(subtotal, hora);
        return taxa + AdicionalDeChuva;
    }
}
