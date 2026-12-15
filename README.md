# Pizzaria Byte, semana 10 (M2S10)

Preparando a API para o mundo real. É a solução da semana 09, com a MotoByte (a API do
parceiro de entregas, da semana 05) de volta e um projeto Exemplos novo.

```
dotnet build PizzariaByte.slnx

cd PizzariaByte.MotoByte
dotnet run                                  # o parceiro, em http://localhost:5300

cd PizzariaByte.Api
dotnet run                                  # a API, em http://localhost:5212 (Development)
dotnet run --launch-profile producao        # a mesma API, em Production

cd PizzariaByte.Exemplos
dotnet run -- leitura                       # ler a configuração direto, pela chave
dotnet run -- log                           # interpolação x log estruturado
```

As requisições da aula estão em `PizzariaByte.Api/PizzariaByte.Api.http`.

## Aula 1: configuração e monitoramento

**Miniatividade de configuração.** No `launchSettings.json`, perfil `http`, acrescente
`"Loja__Nome": "Pizzaria Byte Centro"` em `environmentVariables`. Rode com
`dotnet run -- --Loja:Nome="Pizzaria Byte Norte"` e chame o `GET api/loja`. Tire uma fonte por
vez e explique cada resultado. Ao terminar, tire o `Loja__Nome`.

**Miniatividade de log.** Siga os comentários `MINIATIVIDADE` no `CardapioController`: registre o
item que não existe com um modelo `{Item}` e escolha o nível (justifique).

**Desafio.** Siga os comentários `DESAFIO` no `Program.cs`:

1. Crie `Saude/ManutencaoHealthCheck.cs` (use o `ParceiroHealthCheck` como modelo) com base em
   `Loja:EmManutencao`. Decida o status de cada caso.
2. Registre o health check do parceiro (HttpClient de 2 segundos) e o seu.
3. Mapeie `/health/vivo` e `/health/pronto`. Quais verificações entram em cada um?
4. Mostre os três estados: tudo ligado, MotoByte desligada e `dotnet run -- --Loja:EmManutencao=true`.
