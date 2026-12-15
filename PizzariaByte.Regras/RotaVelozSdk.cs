namespace PizzariaByte.Regras;

// S09, aula 2. Simulação do pacote que o app parceiro
// de entregas (RotaVeloz) distribui. Não é nosso: não
// dá para mudar nomes nem formatos. Não acessa a
// internet; na vida real, faria uma chamada HTTP.
//   - valor do pedido em centavos (int)
//   - período em texto: "DIA" ou "NOITE"
//   - devolve o frete em centavos
public class RotaVelozSdk
{
    public int CotarFrete(int valorDoPedidoEmCentavos,
        string periodo)
    {
        if (valorDoPedidoEmCentavos >= 15000)
            return 0;
        if (periodo == "NOITE")
            return 900;
        return 600;
    }
}
