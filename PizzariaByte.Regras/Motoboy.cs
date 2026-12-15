namespace PizzariaByte.Regras;

// S08, aula 3. O pagamento do motoboy, limpo.
// R$ 5 por entrega de até 3 km, mais R$ 1,50 por km a mais.
// S09, aula 3. Prática 3: o adicional da noite virou uma
// estratégia (IAdicionalDaNoite). O método com bool
// continua, agora chamando o novo: quem já usava não
// percebe a mudança, e os testes antigos seguem verdes.
public static class Motoboy
{
    const decimal ValorBase = 5m;
    const int KmIncluidos = 3;
    const decimal ValorPorKm = 1.50m;

    public static decimal CalcularPagamentoDaNoite(
        List<int> distanciasKm, bool estaChovendo)
    {
        IAdicionalDaNoite adicional = estaChovendo
            ? new AdicionalDeChuva()
            : new SemAdicional();
        return CalcularPagamentoDaNoite(distanciasKm,
            adicional);
    }

    public static decimal CalcularPagamentoDaNoite(
        List<int> distanciasKm,
        IAdicionalDaNoite adicional)
    {
        decimal total = 0;
        foreach (int km in distanciasKm)
            total += CalcularValorDaEntrega(km);

        return total + adicional.Calcular(total);
    }

    public static decimal CalcularValorDaEntrega(
        int km)
    {
        if (km <= 0)
            throw new ArgumentException(
                $"Distância inválida: {km} km");

        if (km <= KmIncluidos)
            return ValorBase;
        int kmExtras = km - KmIncluidos;
        return ValorBase + kmExtras * ValorPorKm;
    }
}
