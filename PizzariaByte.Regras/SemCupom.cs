namespace PizzariaByte.Regras;

// S09, aula 1. O cliente não tem cupom, ou digitou
// um que não existe: o valor fica como está.
public class SemCupom : ICupom
{
    public string Codigo => "(nenhum)";

    public decimal Aplicar(decimal subtotal)
    {
        return subtotal;
    }
}
