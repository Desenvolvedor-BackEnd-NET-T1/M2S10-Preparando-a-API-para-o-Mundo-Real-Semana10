using PizzariaByte.Regras;

namespace PizzariaByte.Testes;

// S09, aula 2. Prática 2: o decorator ComFeriado.
public class ComFeriadoTestes
{
    [Fact]
    public void Feriado_dobra_a_taxa_do_motoboy()
    {
        var forma = new ComFeriado(new EntregaPropria());

        Assert.Equal(14m, forma.CalcularTaxa(50m, 20));
    }

    [Fact]
    public void Feriado_dobra_a_taxa_noturna()
    {
        var forma = new ComFeriado(new EntregaPropria());

        Assert.Equal(24m, forma.CalcularTaxa(50m, 22));
    }

    [Fact]
    public void Entrega_gratis_continua_gratis()
    {
        var forma = new ComFeriado(new EntregaPropria());

        Assert.Equal(0m, forma.CalcularTaxa(100m, 20));
    }

    [Fact]
    public void Feriado_tambem_dobra_o_parceiro()
    {
        var forma = new ComFeriado(
            new EntregaPeloParceiro(new RotaVelozSdk()));

        Assert.Equal(18m, forma.CalcularTaxa(50m, 18));
    }

    // A regra: o feriado dobra a taxa, mas não a chuva.
    // (7 x 2) + 3 = 17. Monte na ordem certa.
    [Fact]
    public void Chuva_no_feriado_nao_dobra_a_chuva()
    {
        IFormaDeEntrega forma =
            new ComChuva(new ComFeriado(new EntregaPropria()));

        Assert.Equal(17m, forma.CalcularTaxa(50m, 20));
    }
}
