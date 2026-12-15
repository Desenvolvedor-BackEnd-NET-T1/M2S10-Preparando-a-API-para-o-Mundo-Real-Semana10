using PizzariaByte.Regras;

namespace PizzariaByte.Testes;

// S09, aula 3. O CaixaService recebe as dependências
// pelo construtor: o teste escolhe o que entregar.
public class CaixaServiceTestes
{
    // Uma forma de entrega de mentira, só para o teste
    class TaxaFixa : IFormaDeEntrega
    {
        public string Nome => "Taxa fixa";

        public decimal CalcularTaxa(decimal subtotal,
            int hora) => 5m;
    }

    static CaixaService Criar(IFormaDeEntrega entrega)
    {
        var cupons = new CatalogoDeCupons(new ICupom[]
            { new CupomDezPorCento(), new CupomMenosCinco() });
        return new CaixaService(cupons, entrega);
    }

    static Pedido PedidoDaSemana(int hora = 20)
    {
        var itens = new List<string>
            { "calabresa", "calabresa", "refri" };
        return new Pedido(itens, "BYTE10",
            EhEntrega: true, Hora: hora);
    }

    // Refatoração: o mesmo valor do Caixa antigo
    [Fact]
    public void Pedido_da_semana_continua_95_20()
    {
        CaixaService caixa = Criar(new EntregaPropria());

        Assert.Equal(95.20m,
            caixa.FecharPedido(PedidoDaSemana()));
    }

    [Fact]
    public void Com_uma_entrega_de_mentira()
    {
        CaixaService caixa = Criar(new TaxaFixa());

        Assert.Equal(93.20m,
            caixa.FecharPedido(PedidoDaSemana()));
    }

    [Fact]
    public void Retirada_nao_chama_a_entrega()
    {
        CaixaService caixa = Criar(new TaxaFixa());
        Pedido retirada =
            PedidoDaSemana() with { EhEntrega = false };

        Assert.Equal(88.20m, caixa.FecharPedido(retirada));
    }

    [Fact]
    public void Pedido_sem_itens_e_recusado()
    {
        CaixaService caixa = Criar(new EntregaPropria());
        var vazio = new Pedido(new List<string>(), "",
            EhEntrega: false, Hora: 20);

        Assert.Throws<PedidoInvalidoException>(() =>
            caixa.FecharPedido(vazio));
    }

    // Regra nova da sexta: a hora, no domínio
    [Theory]
    [InlineData(-1)]
    [InlineData(24)]
    [InlineData(25)]
    public void Hora_fora_de_0_a_23_e_recusada(int hora)
    {
        CaixaService caixa = Criar(new EntregaPropria());

        var erro = Assert.Throws<PedidoInvalidoException>(
            () => caixa.FecharPedido(PedidoDaSemana(hora)));
        Assert.Equal($"Hora inválida: {hora}", erro.Message);
    }

    [Theory]
    [InlineData(0, 95.20)]
    [InlineData(23, 100.20)]   // taxa noturna
    public void Horas_0_e_23_sao_aceitas(int hora,
        decimal esperado)
    {
        CaixaService caixa = Criar(new EntregaPropria());

        Assert.Equal(esperado,
            caixa.FecharPedido(PedidoDaSemana(hora)));
    }

    // O with da aula 1 não escapa mais
    [Fact]
    public void Hora_25_pelo_with_tambem_e_recusada()
    {
        CaixaService caixa = Criar(new EntregaPropria());
        Pedido certo = new PedidoBuilder()
            .Com("refri").ParaEntrega(20).Montar();

        Assert.Throws<PedidoInvalidoException>(() =>
            caixa.FecharPedido(certo with { Hora = 25 }));
    }
}
