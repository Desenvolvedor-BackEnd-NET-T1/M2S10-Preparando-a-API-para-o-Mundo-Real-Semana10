namespace PizzariaByte.Api.Modelos;

// S10, aula 2. O que a nossa API responde: o frete
// e quem vai entregar (a MotoByte ou o motoboy próprio).
public class CotacaoDeFrete
{
    public string Cep { get; set; }
    public decimal Valor { get; set; }
    public int PrazoMinutos { get; set; }
    public string Entregador { get; set; }
}
