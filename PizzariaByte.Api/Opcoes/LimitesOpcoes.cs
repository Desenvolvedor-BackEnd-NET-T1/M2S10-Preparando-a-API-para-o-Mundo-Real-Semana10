namespace PizzariaByte.Api.Opcoes;

// S10, aula 2. Quantas requisições cabem em cada
// janela de tempo (seção Limites do appsettings).
public class LimitesOpcoes
{
    public int JanelaSegundos { get; set; }
    public int PedidosPorJanela { get; set; }
    public int FretesPorJanela { get; set; }
}
