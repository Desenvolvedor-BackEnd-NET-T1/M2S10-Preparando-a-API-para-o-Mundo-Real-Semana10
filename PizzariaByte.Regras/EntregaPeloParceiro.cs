namespace PizzariaByte.Regras;

// S09, aula 2. Adapter: faz o RotaVeloz cumprir o
// nosso contrato. Converte na ida (reais para
// centavos, hora para período) e na volta
// (centavos para reais).
public class EntregaPeloParceiro : IFormaDeEntrega
{
    const int InicioDaNoite = 18;

    readonly RotaVelozSdk _sdk;

    public EntregaPeloParceiro(RotaVelozSdk sdk)
    {
        _sdk = sdk;
    }

    public string Nome => "RotaVeloz";

    public decimal CalcularTaxa(decimal subtotal,
        int hora)
    {
        int centavos = (int)Math.Round(subtotal * 100);
        string periodo =
            hora >= InicioDaNoite ? "NOITE" : "DIA";

        int frete = _sdk.CotarFrete(centavos, periodo);
        return frete / 100m;
    }
}
