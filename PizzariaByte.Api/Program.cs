// A API da Pizzaria Byte. Swagger em /swagger
// (só no ambiente de desenvolvimento).
using PizzariaByte.Api.Opcoes;
using PizzariaByte.Api.Saude;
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

// DESAFIO. Registre aqui as verificações de saúde:
// o HttpClient do ParceiroHealthCheck (2 segundos),
// o "parceiro" e a sua verificação de manutenção.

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

app.MapControllers();

// DESAFIO. Mapeie /health/vivo e /health/pronto.
// Decida: quais verificações entram em cada um?

app.Run();
