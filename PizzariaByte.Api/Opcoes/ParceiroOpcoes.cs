using System.ComponentModel.DataAnnotations;

namespace PizzariaByte.Api.Opcoes;

// S10, aula 1. Onde está a API do parceiro de
// entregas. Muda de um ambiente para outro.
public class ParceiroOpcoes
{
    [Required]
    public string Nome { get; set; }

    [Required, Url]
    public string UrlBase { get; set; }
}
