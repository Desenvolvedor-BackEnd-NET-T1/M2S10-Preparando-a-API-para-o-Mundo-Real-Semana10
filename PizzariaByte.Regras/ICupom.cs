namespace PizzariaByte.Regras;

// S09, aula 1. O contrato de todo cupom: recebe
// o subtotal e devolve o valor com o desconto.
public interface ICupom
{
    string Codigo { get; }

    decimal Aplicar(decimal subtotal);
}
