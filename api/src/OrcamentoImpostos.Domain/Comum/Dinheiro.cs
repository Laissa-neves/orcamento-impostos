namespace OrcamentoImpostos.Domain.Comum;

public static class Dinheiro
{
    // meio centavo arredonda para cima, como na calculadora
    public static decimal Arredondar(decimal valor) => Math.Round(valor, 2, MidpointRounding.AwayFromZero);

    public static bool TemAteDuasCasas(decimal valor) => valor == Math.Round(valor, 2);
}
