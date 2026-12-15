namespace PizzariaByte.Regras;

// S09, aula 1. Numera os pedidos: 1, 2, 3...
// Classe comum, com construtor público. Quem
// garante que a API inteira usa um objeto só
// é o AddSingleton, no Program.cs da API.
//
// Só para aprender o ciclo de vida. O número
// fica na memória: reiniciou a API, volta a 1;
// duas cópias da API rodando, números repetidos.
// Em produção, o número do pedido vem do banco.
public class ContadorDePedidos
{
    readonly object _trava = new();
    int _ultimo;

    public int Proximo()
    {
        // Duas requisições ao mesmo tempo são duas
        // threads: o lock deixa entrar uma por vez
        lock (_trava)
        {
            _ultimo++;
            return _ultimo;
        }
    }
}
