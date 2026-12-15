namespace PizzariaByte.Regras;

// Aula 3. Uma exceção do negócio: o pedido quebrou
// uma regra da pizzaria (item fora do cardápio ou
// pedido vazio). A API trata só esta como 400.
public class PedidoInvalidoException : Exception
{
    public PedidoInvalidoException(string mensagem)
        : base(mensagem)
    {
    }
}
