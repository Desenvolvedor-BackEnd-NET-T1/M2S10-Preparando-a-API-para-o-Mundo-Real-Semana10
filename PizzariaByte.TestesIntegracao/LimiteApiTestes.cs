using System.Net;
using System.Net.Http.Json;

namespace PizzariaByte.TestesIntegracao;

// S10, aula 3. MINIATIVIDADE DE TESTE.
// O limite de pedidos da aula 2: 5 a cada 10 segundos.
// Antes de escrever: quantos pedidos o teste manda?
// Qual status cada um deve receber?
public class LimiteApiTestes
{
    [Fact(Skip = "Miniatividade: escreva o teste e tire o Skip")]
    public async Task O_sexto_pedido_seguido_recebe_429()
    {
        // Arrange: a API de teste, o cliente e um pedido

        // Act: cinco pedidos seguidos, e depois o sexto

        // Assert: os cinco com 200, o sexto com 429
    }
}
