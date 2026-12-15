using System.ComponentModel.DataAnnotations;

namespace PizzariaByte.Api.Opcoes;

// S10, aula 1. A seção "Loja" do appsettings
// vira um objeto: o padrão Options.
public class LojaOpcoes
{
    [Required]
    public string Nome { get; set; }

    [Required]
    public string Telefone { get; set; }

    // Um int nunca fica vazio: se a chave faltar,
    // vira 0. Quem pega isso é o [Range].
    [Range(10, 120)]
    public int TempoDeEntregaMinutos { get; set; }

    public bool EmManutencao { get; set; }
}
