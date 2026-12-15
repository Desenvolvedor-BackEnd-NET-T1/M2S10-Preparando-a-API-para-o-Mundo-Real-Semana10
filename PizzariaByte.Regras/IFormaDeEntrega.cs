namespace PizzariaByte.Regras;

// S09, aula 2. Strategy: o contrato de toda forma
// de levar o pedido ao cliente.
// O contrato: para hora de 0 a 23, devolve a taxa,
// zero ou mais, sem lançar exceção.
public interface IFormaDeEntrega
{
    string Nome { get; }

    decimal CalcularTaxa(decimal subtotal, int hora);
}
