using System.Net;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using PizzariaByte.Api.Modelos;
using PizzariaByte.Api.Opcoes;
using PizzariaByte.Regras;
using Polly;

namespace PizzariaByte.Api.Servicos;

// S10, aula 2. O frete da MotoByte: guardado na
// memória por alguns minutos, e com um plano B
// (o motoboy próprio) quando ela não responde.
public class FreteService
{
    readonly HttpClient _http;
    readonly IMemoryCache _cache;
    readonly ParceiroOpcoes _parceiro;
    readonly CacheOpcoes _tempos;
    readonly LojaOpcoes _loja;
    readonly ILogger<FreteService> _log;

    public FreteService(HttpClient http,
        IMemoryCache cache,
        IOptions<ParceiroOpcoes> parceiro,
        IOptions<CacheOpcoes> tempos,
        IOptions<LojaOpcoes> loja,
        ILogger<FreteService> log)
    {
        _http = http;
        _cache = cache;
        _parceiro = parceiro.Value;
        _tempos = tempos.Value;
        _loja = loja.Value;
        _log = log;
    }

    // Cache + plano B. Devolve null se o CEP
    // estiver fora da área de entrega.
    public async Task<CotacaoDeFrete> CotarAsync(
        string cep)
    {
        try
        {
            return await BuscarComCacheAsync(cep);
        }
        catch (HttpRequestException erro)
        {
            return PlanoB(cep, erro);
        }
        catch (ExecutionRejectedException erro)
        {
            return PlanoB(cep, erro);
        }
    }

    // Sem cache e sem plano B: só para comparar
    public Task<CotacaoDeFrete> CotarSemCacheAsync(
        string cep)
    {
        return BuscarNaMotoByteAsync(cep);
    }

    async Task<CotacaoDeFrete> BuscarComCacheAsync(
        string cep)
    {
        // MINIATIVIDADE DE CACHE. Algo está errado
        // aqui. Consulte dois CEPs diferentes.
        return await _cache.GetOrCreateAsync(
            "frete", async item =>
            {
                item.AbsoluteExpirationRelativeToNow =
                    TimeSpan.FromMinutes(_tempos.FreteMinutos);
                return await BuscarNaMotoByteAsync(cep);
            });
    }

    async Task<CotacaoDeFrete> BuscarNaMotoByteAsync(
        string cep)
    {
        _log.LogInformation(
            "Consultando a MotoByte: CEP {Cep}", cep);
        var resposta = await _http.GetAsync(
            $"{_parceiro.UrlBase}/api/frete/{cep}");
        if (resposta.StatusCode == HttpStatusCode.NotFound)
            return null; // fora da área de entrega
        resposta.EnsureSuccessStatusCode();

        var frete = await resposta.Content
            .ReadFromJsonAsync<FreteDoParceiro>();
        return new CotacaoDeFrete
        {
            Cep = cep,
            Valor = frete.Valor,
            PrazoMinutos = frete.PrazoMinutos,
            Entregador = _parceiro.Nome,
        };
    }

    CotacaoDeFrete PlanoB(string cep, Exception erro)
    {
        _log.LogWarning(erro,
            "Sem MotoByte (CEP {Cep}): entrega própria",
            cep);
        return new CotacaoDeFrete
        {
            Cep = cep,
            Valor = Entrega.TaxaNormal,
            PrazoMinutos = _loja.TempoDeEntregaMinutos,
            Entregador = "Motoboy próprio",
        };
    }
}
