namespace PizzariaByte.Regras;

// S09, aula 1. Simple Factory: o único lugar que
// sabe qual classe atende cada código de cupom.
// Cupom novo: uma classe nova e uma linha aqui.
public static class CupomFabrica
{
    public static ICupom Criar(string codigo)
    {
        // "byte10" e "Byte10" também valem
        // (ToUpperInvariant não depende do idioma)
        string maiusculo =
            codigo?.ToUpperInvariant();

        return maiusculo switch
        {
            "BYTE10" => new CupomDezPorCento(),
            "MENOS5" => new CupomMenosCinco(),
            "NATAL15" => new CupomNatal(),
            _ => new SemCupom(),
        };
    }
}
