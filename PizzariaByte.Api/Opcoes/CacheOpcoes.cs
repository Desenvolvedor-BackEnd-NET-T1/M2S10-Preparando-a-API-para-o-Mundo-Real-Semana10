using System.ComponentModel.DataAnnotations;

namespace PizzariaByte.Api.Opcoes;

// S10, aula 2. Quanto tempo cada resposta fica
// guardada na memória (seção Cache do appsettings).
public class CacheOpcoes
{
    [Range(1, 60)]
    public int FreteMinutos { get; set; }

    // Desafio: o endereço de um CEP quase não muda
    [Range(1, 1440)]
    public int CepMinutos { get; set; }
}
