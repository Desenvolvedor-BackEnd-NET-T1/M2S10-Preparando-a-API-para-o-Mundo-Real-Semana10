using System.Net;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using PizzariaByte.Api.Modelos;
using PizzariaByte.Api.Opcoes;

namespace PizzariaByte.Api.Servicos;

// S10, aula 2 (desafio). O endereço de um CEP, pela
// cópia do ViaCEP que roda dentro da MotoByte.
public class CepService
{
    readonly HttpClient _http;
    readonly IMemoryCache _cache;
    readonly ParceiroOpcoes _parceiro;
    readonly CacheOpcoes _tempos;
    readonly ILogger<CepService> _log;

    public CepService(HttpClient http,
        IMemoryCache cache,
        IOptions<ParceiroOpcoes> parceiro,
        IOptions<CacheOpcoes> tempos,
        ILogger<CepService> log)
    {
        _http = http;
        _cache = cache;
        _parceiro = parceiro.Value;
        _tempos = tempos.Value;
        _log = log;
    }

    // Devolve null se o CEP não existir
    public async Task<Endereco> BuscarAsync(string cep)
    {
        return await _cache.GetOrCreateAsync(
            $"cep:{cep}", async item =>
            {
                item.AbsoluteExpirationRelativeToNow =
                    TimeSpan.FromMinutes(_tempos.CepMinutos);
                return await BuscarNaMotoByteAsync(cep);
            });
    }

    async Task<Endereco> BuscarNaMotoByteAsync(string cep)
    {
        _log.LogInformation(
            "Consultando o CEP {Cep}", cep);
        var resposta = await _http.GetAsync(
            $"{_parceiro.UrlBase}/ws/{cep}/json/");
        if (resposta.StatusCode == HttpStatusCode.BadRequest)
            return null; // CEP mal digitado
        resposta.EnsureSuccessStatusCode();

        var endereco = await resposta.Content
            .ReadFromJsonAsync<Endereco>();
        if (endereco.Erro != null)
            return null; // CEP que não existe
        return endereco;
    }
}
