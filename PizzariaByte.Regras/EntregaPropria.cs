namespace PizzariaByte.Regras;

// S09, aula 2. O motoboy da pizzaria. A conta
// continua na Entrega da S08 (static, uma função
// pura): esta classe só a coloca atrás do contrato.
public class EntregaPropria : IFormaDeEntrega
{
    public string Nome => "Motoboy próprio";

    public decimal CalcularTaxa(decimal subtotal,
        int hora)
    {
        return Entrega.CalcularTaxa(subtotal, hora);
    }
}
