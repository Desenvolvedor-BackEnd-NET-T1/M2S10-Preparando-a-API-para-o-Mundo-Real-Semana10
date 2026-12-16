// S10. Exemplos de console da semana 10.
// dotnet run -- <nome>
var exemplos = new Dictionary<string, Action<string[]>>
{
    ["leitura"] = E01_LeituraDireta.Rodar,
    ["log"] = E02_LogEstruturado.Rodar,
    ["tentar"] = E03_TentarDeNovo.Rodar,
};

if (args.Length == 0 || !exemplos.ContainsKey(args[0]))
{
    Console.WriteLine("Exemplos: " + string.Join(", ", exemplos.Keys));
    return;
}
exemplos[args[0]](args[1..]);
