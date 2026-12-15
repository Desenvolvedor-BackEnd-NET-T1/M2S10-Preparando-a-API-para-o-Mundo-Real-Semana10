namespace PizzariaByte.Regras;

// S09, aula 2. O cliente busca no balcão:
// não tem taxa. Zero cumpre o contrato.
public class Retirada : IFormaDeEntrega
{
    public string Nome => "Retirada no balcão";

    public decimal CalcularTaxa(decimal subtotal,
        int hora)
    {
        return 0;
    }
}
