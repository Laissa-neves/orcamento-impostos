using OrcamentoImpostos.Domain.Clientes;

namespace OrcamentoImpostos.Domain.Simples;

/// <summary>
/// Tabelas dos Anexos I a V da Lei Complementar 123/2006, na redação dada pela Lei Complementar 155/2016,
/// em vigor desde 01/01/2018. Este é o único lugar do sistema com esses números.
/// </summary>
public static class TabelasSimplesNacional
{
    /// <summary>Teto de receita bruta anual do Simples Nacional (art. 3º, II).</summary>
    public const decimal LimiteReceitaBruta = 4_800_000m;

    /// <summary>Acima dele, ICMS e ISS deixam de ser recolhidos no DAS (art. 13-A).</summary>
    public const decimal SublimiteIcmsIss = 3_600_000m;

    private static readonly decimal[] LimitesDasFaixas = [180_000m, 360_000m, 720_000m, 1_800_000m, 3_600_000m, 4_800_000m];

    // alíquota nominal e parcela a deduzir de cada faixa, da 1ª à 6ª
    private static readonly Dictionary<AnexoSimples, (decimal Aliquota, decimal Deducao)[]> Valores = new()
    {
        // comércio
        [AnexoSimples.I] =
        [
            (0.04m, 0m), (0.073m, 5_940m), (0.095m, 13_860m),
            (0.107m, 22_500m), (0.143m, 87_300m), (0.19m, 378_000m),
        ],
        // indústria
        [AnexoSimples.II] =
        [
            (0.045m, 0m), (0.078m, 5_940m), (0.10m, 13_860m),
            (0.112m, 22_500m), (0.147m, 85_500m), (0.30m, 720_000m),
        ],
        // serviços (inclui os do Fator R igual ou acima de 28%)
        [AnexoSimples.III] =
        [
            (0.06m, 0m), (0.112m, 9_360m), (0.135m, 17_640m),
            (0.16m, 35_640m), (0.21m, 125_640m), (0.33m, 648_000m),
        ],
        // serviços com CPP fora do DAS (limpeza, vigilância, obras, advocacia)
        [AnexoSimples.IV] =
        [
            (0.045m, 0m), (0.09m, 8_100m), (0.102m, 12_420m),
            (0.14m, 39_780m), (0.22m, 183_780m), (0.33m, 828_000m),
        ],
        // serviços intelectuais com Fator R abaixo de 28%
        [AnexoSimples.V] =
        [
            (0.155m, 0m), (0.18m, 4_500m), (0.195m, 9_900m),
            (0.205m, 17_100m), (0.23m, 62_100m), (0.305m, 540_000m),
        ],
    };

    private static readonly Dictionary<AnexoSimples, IReadOnlyList<FaixaSimples>> Faixas =
        Valores.ToDictionary(par => par.Key, par => MontarFaixas(par.Value));

    public static IReadOnlyList<FaixaSimples> DoAnexo(AnexoSimples anexo) =>
        Faixas.TryGetValue(anexo, out var faixas)
            ? faixas
            : throw new Comum.DomainException("anexo", "Anexo inválido.");

    private static IReadOnlyList<FaixaSimples> MontarFaixas((decimal Aliquota, decimal Deducao)[] valores) =>
        valores
            .Select((valor, i) => new FaixaSimples(
                Numero: i + 1,
                ReceitaDe: i == 0 ? 0m : LimitesDasFaixas[i - 1] + 0.01m,
                ReceitaAte: LimitesDasFaixas[i],
                AliquotaNominal: valor.Aliquota,
                ParcelaADeduzir: valor.Deducao))
            .ToList()
            .AsReadOnly();
}
