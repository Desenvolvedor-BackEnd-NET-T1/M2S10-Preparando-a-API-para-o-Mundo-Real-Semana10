// S10, aula 2. Tentar de novo, feito à mão.
// Funciona, mas tem problemas (veja os slides).
// MotoByte rodando com --Simulacao:Instavel=true
// dotnet run -- tentar
public static class E03_TentarDeNovo
{
    static readonly HttpClient http = new HttpClient();

    public static void Rodar(string[] args)
    {
        string url =
            "http://localhost:5300/api/frete/88010000";

        for (int tentativa = 1; tentativa <= 3; tentativa++)
        {
            var resposta = http.GetAsync(url).Result;
            int status = (int)resposta.StatusCode;
            Console.WriteLine(
                $"Tentativa {tentativa}: {status}");
            if (resposta.IsSuccessStatusCode)
                break;
        }
    }
}
