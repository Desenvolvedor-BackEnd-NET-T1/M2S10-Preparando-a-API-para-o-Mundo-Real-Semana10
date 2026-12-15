namespace PizzariaByte.Regras;

// S09, aula 3. Aberto para extensão: os cupons chegam
// pelo construtor (o contêiner entrega todos os ICupom
// registrados). Cupom novo: uma classe nova e uma linha
// no Program.cs. Esta classe não muda mais.
public class CatalogoDeCupons : ICatalogoDeCupons
{
    readonly List<ICupom> _cupons;

    public CatalogoDeCupons(IEnumerable<ICupom> cupons)
    {
        _cupons = cupons.ToList();
    }

    public ICupom Buscar(string codigo)
    {
        foreach (ICupom cupom in _cupons)
        {
            if (string.Equals(cupom.Codigo, codigo,
                    StringComparison.OrdinalIgnoreCase))
                return cupom;
        }
        return new SemCupom();
    }
}
