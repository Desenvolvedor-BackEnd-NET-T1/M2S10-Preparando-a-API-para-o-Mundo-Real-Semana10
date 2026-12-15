namespace PizzariaByte.Regras;

// Aula 3. O cardápio. Quando o item não existe, avisa
// com uma exceção, em vez de cobrar zero e seguir.
public static class Cardapio
{
    // OrdinalIgnoreCase: "Calabresa" e "calabresa" são
    // a mesma chave. Compara letra a letra, ignorando
    // maiúsculas, sem depender do idioma do computador.
    static readonly Dictionary<string, decimal> _precos =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["calabresa"] = 45m,
            ["margherita"] = 40m,
            ["refri"] = 8m,
        };

    public static bool Existe(string item)
    {
        return item is not null
            && _precos.ContainsKey(item);
    }

    public static decimal BuscarPreco(string item)
    {
        if (string.IsNullOrWhiteSpace(item))
            throw new PedidoInvalidoException(
                "Informe o item do pedido.");

        if (!_precos.TryGetValue(item,
                out decimal preco))
            throw new PedidoInvalidoException(
                $"Item não existe no cardápio: {item}");

        return preco;
    }
}
