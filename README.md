# Pizzaria Byte, semana 10 (M2S10)

Preparando a API para o mundo real. É a solução da semana 09, com a MotoByte (a API do
parceiro de entregas, da semana 05) de volta e um projeto Exemplos novo.

```
dotnet build PizzariaByte.slnx
dotnet test PizzariaByte.slnx               # testes de unidade e de integração

cd PizzariaByte.MotoByte
dotnet run                                  # o parceiro, em http://localhost:5300

cd PizzariaByte.Api
dotnet run                                  # a API, em http://localhost:5212 (Development)
dotnet run --launch-profile producao        # a mesma API, em Production

cd PizzariaByte.Exemplos
dotnet run -- leitura                       # ler a configuração direto, pela chave
dotnet run -- log                           # interpolação x log estruturado
dotnet run -- tentar                        # tentar de novo, feito à mão
```

As requisições da aula estão em `PizzariaByte.Api/PizzariaByte.Api.http`.

## Aula 1: configuração e monitoramento

Já resolvida nesta pasta (miniatividades e desafio).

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

## Aula 2: cache, limite de requisições e resiliência

Já resolvida nesta pasta (miniatividades e desafio).

Pacote novo: `Microsoft.Extensions.Http.Resilience` (o `dotnet build` baixa, precisa de internet).
A MotoByte agora simula um parceiro lento (800 ms por consulta) e aceita
`--Simulacao:Instavel=true` (duas de cada três consultas dão erro) e `--Simulacao:Reajuste=10`.

**Miniatividade de cache.** Consulte o frete do CEP 88010000 e depois o do 88058000. O que veio?
Encontre o defeito no `FreteService` (comentário `MINIATIVIDADE DE CACHE`) e corrija.

**Miniatividade de limite.** Siga os comentários `MINIATIVIDADE DE LIMITE`:

1. Na seção `Limites` do `appsettings.json`, crie `FretesPorJanela` (e a propriedade no
   `LimitesOpcoes`). Escolha o número e justifique.
2. Crie a política `"frete"` no `Program.cs` e use no `FreteController`.
3. Antes de testar: qual requisição recebe o primeiro 429?

**Desafio.** A consulta de CEP resiliente (comentários `DESAFIO` no `Program.cs`, no
`CepService` e no `CepController`):

1. O mesmo CEP não vai à MotoByte de novo durante a validade, e a validade vem do appsettings.
2. Com a MotoByte instável (`--Simulacao:Instavel=true`), a consulta responde 200.
3. Com a MotoByte desligada, o cliente recebe uma resposta clara, nunca 500, e o log registra.

## Aula 3: testes de integração, CI e entrega

Projeto novo: `PizzariaByte.TestesIntegracao`, com o pacote `Microsoft.AspNetCore.Mvc.Testing`
10.0.13. Os testes sobem a API de verdade, com uma MotoByte falsa no lugar da real (não precisa
deixar a MotoByte rodando).

**Miniatividade de teste.** Abra o `LimiteApiTestes.cs` (comentário `MINIATIVIDADE DE TESTE`).
Antes de escrever: quantos pedidos o teste manda, e qual status cada um deve receber? Escreva o
teste, tire o `Skip` e rode `dotnet test`.

**Miniatividade de CI.** Clique em **Use this template** e crie o seu repositório (público). No
seu repositório, edite o `.github/workflows/ci.yml` pelo GitHub: falta um passo (comentário
`MINIATIVIDADE DE CI`). Na aba Actions, confira o verde, quebre um teste de propósito e veja o
vermelho.

**Desafio.** Os testes da consulta de CEP, no `CepApiTestes.cs` (comentário `DESAFIO`). Use o
`FreteApiTestes` como modelo:

1. MotoByte ligada: o `GET api/cep/88010000` traz o logradouro que a MotoByte falsa devolve.
2. MotoByte instável: a consulta responde 200. Quantas vezes a API chamou a MotoByte?
3. MotoByte desligada: a consulta responde o status que decidimos na aula 2.
