using System.Globalization;

namespace OrcamentoImpostos.Infrastructure.Pdf;

// a API roda com globalização invariante; a formatação brasileira é montada aqui
internal static class Formato
{
    public static string Moeda(decimal valor) => "R$ " + Numero(valor, 2);

    public static string Percentual(decimal fracao, int casas = 2) => Numero(fracao * 100, casas) + "%";

    public static string Numero(decimal valor, int casas)
    {
        var texto = valor.ToString("#,##0." + new string('0', casas), CultureInfo.InvariantCulture);
        return texto.Replace(',', '_').Replace('.', ',').Replace('_', '.');
    }

    // horário de Brasília, sem horário de verão desde 2019
    public static string Data(DateTime utc) => utc.AddHours(-3).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
}
