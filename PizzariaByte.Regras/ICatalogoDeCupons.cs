namespace PizzariaByte.Regras;

// S09, aula 3. Quem procura o cupom pelo código.
// O CaixaService depende deste contrato, não de
// uma classe concreta (inversão de dependência).
public interface ICatalogoDeCupons
{
    ICupom Buscar(string codigo);
}
