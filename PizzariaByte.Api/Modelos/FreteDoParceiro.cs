using System.Text.Json.Serialization;

namespace PizzariaByte.Api.Modelos;

// S10, aula 2. O que a MotoByte responde. Ela usa
// nomes com sublinhado (valor_frete), como na S05.
public class FreteDoParceiro
{
    [JsonPropertyName("valor_frete")]
    public decimal Valor { get; set; }

    [JsonPropertyName("prazo_minutos")]
    public int PrazoMinutos { get; set; }
}
