using System.Text.Json.Serialization;

namespace PizzariaByte.Api.Modelos;

// S10, aula 2 (desafio). O endereço no formato do
// ViaCEP. CEP que não existe vem com "erro": "true".
public class Endereco
{
    public string Cep { get; set; }
    public string Logradouro { get; set; }
    public string Bairro { get; set; }
    public string Localidade { get; set; }
    public string Uf { get; set; }
    [JsonIgnore(Condition =
        JsonIgnoreCondition.WhenWritingNull)]
    public string Erro { get; set; }
}
