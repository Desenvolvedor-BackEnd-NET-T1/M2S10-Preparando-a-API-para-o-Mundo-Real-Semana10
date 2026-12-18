// A API da Pizzaria Byte. Swagger em /swagger
// (só no ambiente de desenvolvimento).
using Microsoft.AspNetCore.RateLimiting;
using PizzariaByte.Api.Opcoes;
using PizzariaByte.Api.Saude;
using PizzariaByte.Api.Servicos;
using PizzariaByte.Regras;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// S10, aula 1. Seções do appsettings viram objetos.
// Se faltar algo obrigatório, a API nem inicia.
builder.Services.AddOptions<LojaOpcoes>()
    .BindConfiguration("Loja")
    .ValidateDataAnnotations()
    .ValidateOnStart();
builder.Services.AddOptions<ParceiroOpcoes>()
    .BindConfiguration("Parceiro")
    .ValidateDataAnnotations()
    .ValidateOnStart();

// S10, aula 1. Fora do desenvolvimento, cada
// linha do log sai em JSON, com os campos separados.
if (!builder.Environment.IsDevelopment())
    builder.Logging.AddJsonConsole();

// S10, aula 1. Verificações de saúde. O parceiro
// tem 2 segundos para responder.
builder.Services.AddHttpClient<ParceiroHealthCheck>(
    http => http.Timeout = TimeSpan.FromSeconds(2));
builder.Services.AddHealthChecks()
    .AddCheck<ParceiroHealthCheck>("parceiro")
    .AddCheck<ManutencaoHealthCheck>("manutencao");

// S10, aula 2. Cache: guarda respostas na memória
// da própria API, pelo tempo da seção Cache.
builder.Services.AddMemoryCache();
builder.Services.AddOptions<CacheOpcoes>()
    .BindConfiguration("Cache")
    .ValidateDataAnnotations()
    .ValidateOnStart();

// S10, aula 2. Quem chama a MotoByte, com as
// estratégias de resiliência (Servicos/).
builder.Services.AddHttpClient<FreteService>()
    .AddResilienceHandler("frete",
        ResilienciaDaMotoByte.Configurar);
builder.Services.AddHttpClient<CepService>()
    .AddResilienceHandler("cep",
        ResilienciaDaMotoByte.Configurar);

// S10, aula 2. Limite de requisições: cada política
// aceita N pedidos por janela; o resto recebe 429.
LimitesOpcoes limites = builder.Configuration
    .GetSection("Limites").Get<LimitesOpcoes>();
builder.Services.AddRateLimiter(opcoes =>
{
    opcoes.RejectionStatusCode =
        StatusCodes.Status429TooManyRequests;
    opcoes.AddFixedWindowLimiter("pedidos", janela =>
    {
        janela.PermitLimit = limites.PedidosPorJanela;
        janela.Window =
            TimeSpan.FromSeconds(limites.JanelaSegundos);
    });
    // Resposta da miniatividade
    opcoes.AddFixedWindowLimiter("frete", janela =>
    {
        janela.PermitLimit = limites.FretesPorJanela;
        janela.Window =
            TimeSpan.FromSeconds(limites.JanelaSegundos);
    });
});

// S09. Um contador para a API toda (só para a aula).
builder.Services.AddSingleton<ContadorDePedidos>();

// S09, aula 3. Aqui (e só aqui) se escolhem as classes
// concretas. Cupom novo: a classe e uma linha a mais.
builder.Services.AddSingleton<ICupom, CupomDezPorCento>();
builder.Services.AddSingleton<ICupom, CupomMenosCinco>();
builder.Services.AddSingleton<ICupom, CupomNatal>();
builder.Services.AddSingleton<ICatalogoDeCupons,
    CatalogoDeCupons>();
builder.Services.AddSingleton<IFormaDeEntrega,
    EntregaPropria>();
builder.Services.AddScoped<CaixaService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// S10, aula 2. Antes dos controllers: confere o
// limite de quem tem [EnableRateLimiting].
app.UseRateLimiter();

app.MapControllers();

// S10, aula 1. Vivo: a API responde (não roda
// nenhuma verificação). Pronto: roda todas.
app.MapHealthChecks("/health/vivo", new()
{
    Predicate = _ => false,
});
app.MapHealthChecks("/health/pronto", new()
{
    ResponseWriter = RespostaDaSaude.Escrever,
});

app.Run();

// S10, aula 3. Deixa os testes de integração
// enxergarem o Program (WebApplicationFactory).
public partial class Program { }
