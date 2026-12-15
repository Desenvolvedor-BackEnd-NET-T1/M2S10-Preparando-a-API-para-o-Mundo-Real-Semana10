namespace PizzariaByte.Regras;

// S08: o cupom era um if dentro deste método.
// S09, aula 1: quem decide o desconto é o cupom
// que a fábrica cria. O Caixa continua chamando
// Cupom.Aplicar e não percebeu a mudança.
public static class Cupom
{
    public static decimal Aplicar(decimal valor,
        string cupom)
    {
        ICupom escolhido =
            CupomFabrica.Criar(cupom);
        return escolhido.Aplicar(valor);
    }
}
