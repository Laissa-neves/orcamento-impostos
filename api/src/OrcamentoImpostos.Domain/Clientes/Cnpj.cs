using System.Text.RegularExpressions;

namespace OrcamentoImpostos.Domain.Clientes;

/// <summary>
/// CNPJ numérico ou alfanumérico (IN RFB 2.229/2024). Os 12 primeiros caracteres podem ter letras
/// maiúsculas e os 2 últimos são dígitos verificadores calculados pelo módulo 11, com cada
/// caractere valendo o código ASCII menos 48 (0 a 9 continuam valendo 0 a 9, A vale 17).
/// </summary>
public sealed partial record Cnpj
{
    private static readonly int[] PesosPrimeiro = [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
    private static readonly int[] PesosSegundo = [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];

    public string Valor { get; }

    private Cnpj(string valor) => Valor = valor;

    public static Cnpj Criar(string? entrada)
    {
        if (!TryCriar(entrada, out var cnpj)) throw new Comum.DomainException("cnpj", "CNPJ inválido. Confira os números.");
        return cnpj!;
    }

    public static bool TryCriar(string? entrada, out Cnpj? cnpj)
    {
        cnpj = null;
        var limpo = Normalizar(entrada);
        if (!Formato().IsMatch(limpo)) return false;
        if (limpo.Distinct().Count() == 1) return false;

        var primeiro = Digito(limpo[..12], PesosPrimeiro);
        var segundo = Digito(limpo[..12] + primeiro, PesosSegundo);
        if (limpo[12] != primeiro || limpo[13] != segundo) return false;

        cnpj = new Cnpj(limpo);
        return true;
    }

    public static bool EhValido(string? entrada) => TryCriar(entrada, out _);

    /// <summary>Remove a pontuação da máscara e passa as letras para maiúsculas.</summary>
    public static string Normalizar(string? entrada) =>
        string.Concat((entrada ?? "").Where(c => c is not ('.' or '/' or '-' or ' '))).ToUpperInvariant();

    public string Formatado => $"{Valor[..2]}.{Valor[2..5]}.{Valor[5..8]}/{Valor[8..12]}-{Valor[12..]}";

    public override string ToString() => Formatado;

    private static char Digito(string baseCnpj, int[] pesos)
    {
        var soma = 0;
        for (var i = 0; i < pesos.Length; i++) soma += (baseCnpj[i] - '0') * pesos[i];
        var resto = soma % 11;
        return resto < 2 ? '0' : (char)('0' + 11 - resto);
    }

    [GeneratedRegex("^[A-Z0-9]{12}[0-9]{2}$")]
    private static partial Regex Formato();
}
