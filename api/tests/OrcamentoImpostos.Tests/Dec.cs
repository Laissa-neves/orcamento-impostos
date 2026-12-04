using System.Globalization;

namespace OrcamentoImpostos.Tests;

// atributos não aceitam decimal; os valores entram como texto
internal static class Dec
{
    public static decimal D(string valor) => decimal.Parse(valor, CultureInfo.InvariantCulture);
}
