using System.Net;
using System.Text;

namespace PizzariaByte.TestesIntegracao;

public enum ModoDaMotoByte { Ligada, Instavel, Desligada }

// S10, aula 3. Faz o papel da MotoByte nos testes:
// responde na hora, sem rede, do jeito que o teste
// mandar. E conta quantas vezes foi chamada.
public class MotoByteFalsa : HttpMessageHandler
{
    public ModoDaMotoByte Modo { get; set; }
    public int Chamadas { get; private set; }

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage pedido, CancellationToken cancelar)
    {
        Chamadas++;
        if (Modo == ModoDaMotoByte.Desligada)
            throw new HttpRequestException("MotoByte desligada");
        if (Modo == ModoDaMotoByte.Instavel && Chamadas % 3 != 0)
            return Responder(
                HttpStatusCode.ServiceUnavailable, "");

        string caminho = pedido.RequestUri.AbsolutePath;
        if (caminho.StartsWith("/api/frete/"))
            return Responder(HttpStatusCode.OK, Frete);
        if (caminho.StartsWith("/ws/"))
            return Responder(HttpStatusCode.OK, Endereco);
        return Responder(HttpStatusCode.OK, "MotoByte no ar");
    }

    const string Frete =
        """{ "valor_frete": 5.00, "prazo_minutos": 25 }""";

    const string Endereco =
        """{ "cep": "88010-000", "logradouro": "Rua Felipe Schmidt" }""";

    static Task<HttpResponseMessage> Responder(
        HttpStatusCode status, string corpo)
    {
        return Task.FromResult(new HttpResponseMessage(status)
        {
            Content = new StringContent(
                corpo, Encoding.UTF8, "application/json"),
        });
    }
}
