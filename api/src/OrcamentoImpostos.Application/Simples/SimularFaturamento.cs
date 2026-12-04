using OrcamentoImpostos.Application.Abstracoes;
using OrcamentoImpostos.Domain.Clientes;
using OrcamentoImpostos.Domain.Simples;

namespace OrcamentoImpostos.Application.Simples;

/// <summary>"E se eu faturar X a mais?" Compara o RBT12 de hoje com o RBT12 somado a X.</summary>
public sealed record SimularFaturamentoQuery(AnexoSimples Anexo, decimal Rbt12Atual, decimal FaturamentoAdicional)
    : IQuery<SimulacaoDto>;

public sealed record SimulacaoDto(
    AnexoSimples Anexo,
    CenarioDto Atual,
    CenarioDto Projetado,
    bool MudouDeFaixa,
    decimal? DiferencaAliquotaEfetiva,
    decimal? ImpostoSobreAdicional,
    IReadOnlyList<FaixaDto> Faixas);

/// <param name="AcimaDoLimite">RBT12 acima de R$ 4,8 milhões: fora do Simples, sem alíquota.</param>
/// <param name="AcimaDoSublimite">RBT12 acima de R$ 3,6 milhões: ICMS e ISS saem do DAS.</param>
public sealed record CenarioDto(
    decimal Rbt12,
    bool AcimaDoLimite,
    bool AcimaDoSublimite,
    int? Faixa,
    decimal? AliquotaNominal,
    decimal? ParcelaADeduzir,
    decimal? AliquotaEfetiva);

public sealed record FaixaDto(int Numero, decimal ReceitaDe, decimal ReceitaAte, decimal AliquotaNominal, decimal ParcelaADeduzir)
{
    public static FaixaDto De(FaixaSimples faixa) =>
        new(faixa.Numero, faixa.ReceitaDe, faixa.ReceitaAte, faixa.AliquotaNominal, faixa.ParcelaADeduzir);
}

public sealed class SimularFaturamentoHandler : IQueryHandler<SimularFaturamentoQuery, SimulacaoDto>
{
    public const decimal AdicionalMaximo = 100_000_000m;

    public Task<SimulacaoDto> Handle(SimularFaturamentoQuery query, CancellationToken cancellationToken)
    {
        if (!Enum.IsDefined(query.Anexo)) throw new ValidacaoException("anexo", "Anexo inválido.");
        if (query.Rbt12Atual < 0) throw new ValidacaoException("rbt12Atual", "O RBT12 não pode ser negativo.");
        if (CalculadoraSimples.AcimaDoLimite(query.Rbt12Atual))
            throw new ValidacaoException("rbt12Atual", "Com RBT12 acima de R$ 4.800.000,00 a empresa já está fora do Simples.");
        if (query.FaturamentoAdicional <= 0)
            throw new ValidacaoException("faturamentoAdicional", "Informe um faturamento maior que zero.");
        if (query.FaturamentoAdicional > AdicionalMaximo)
            throw new ValidacaoException("faturamentoAdicional", "O faturamento simulado passa de R$ 100.000.000,00.");

        var atual = Cenario(query.Anexo, query.Rbt12Atual);
        var projetado = Cenario(query.Anexo, query.Rbt12Atual + query.FaturamentoAdicional);

        var simulacao = new SimulacaoDto(
            query.Anexo,
            atual,
            projetado,
            MudouDeFaixa: projetado.Faixa != atual.Faixa,
            DiferencaAliquotaEfetiva: projetado.AliquotaEfetiva - atual.AliquotaEfetiva,
            ImpostoSobreAdicional: projetado.AliquotaEfetiva is { } efetiva
                ? Domain.Comum.Dinheiro.Arredondar(query.FaturamentoAdicional * efetiva)
                : null,
            TabelasSimplesNacional.DoAnexo(query.Anexo).Select(FaixaDto.De).ToList());

        return Task.FromResult(simulacao);
    }

    private static CenarioDto Cenario(AnexoSimples anexo, decimal rbt12)
    {
        var acimaDoSublimite = rbt12 > TabelasSimplesNacional.SublimiteIcmsIss;
        if (CalculadoraSimples.AcimaDoLimite(rbt12))
            return new CenarioDto(rbt12, AcimaDoLimite: true, acimaDoSublimite, null, null, null, null);

        var aliquota = CalculadoraSimples.Calcular(anexo, rbt12);
        return new CenarioDto(
            rbt12,
            AcimaDoLimite: false,
            acimaDoSublimite,
            aliquota.Faixa.Numero,
            aliquota.Faixa.AliquotaNominal,
            aliquota.Faixa.ParcelaADeduzir,
            aliquota.AliquotaEfetiva);
    }
}
