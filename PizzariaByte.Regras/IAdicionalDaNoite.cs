namespace PizzariaByte.Regras;

// S09, aula 3. Prática 3. O adicional que o motoboy
// recebe na noite: recebe o total das entregas e
// devolve quanto vai a mais (zero ou mais).
public interface IAdicionalDaNoite
{
    decimal Calcular(decimal totalDasEntregas);
}
