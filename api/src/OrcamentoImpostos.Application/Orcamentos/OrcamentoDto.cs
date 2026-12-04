using OrcamentoImpostos.Domain.Clientes;
using OrcamentoImpostos.Domain.Orcamentos;

namespace OrcamentoImpostos.Application.Orcamentos;

public sealed record OrcamentoDto(
    int Id,
    string Titulo,
    DateTime CriadoEm,
    ClienteDoOrcamentoDto Cliente,
    IReadOnlyList<ItemOrcamentoDto> Itens,
    decimal ValorTotal,
    RegimeTributario Regime,
    TributacaoSimplesDto? Simples)
{
    public static OrcamentoDto De(Orcamento orcamento) => new(
        orcamento.Id,
        orcamento.Titulo,
        orcamento.CriadoEm,
        new ClienteDoOrcamentoDto(orcamento.Cliente.Id, orcamento.Cliente.RazaoSocial, orcamento.Cliente.Cnpj.Formatado),
        orcamento.Itens
            .OrderBy(i => i.Ordem)
            .Select(i => new ItemOrcamentoDto(i.Descricao, i.Quantidade, i.ValorUnitario, i.ValorTotal))
            .ToList(),
        orcamento.ValorTotal,
        orcamento.Regime,
        orcamento.Regime == RegimeTributario.SimplesNacional
            ? new TributacaoSimplesDto(
                orcamento.Anexo!.Value,
                orcamento.Rbt12!.Value,
                orcamento.InicioDeAtividade,
                orcamento.Folha12Meses,
                orcamento.FatorR,
                orcamento.Faixa!.Value,
                orcamento.AliquotaNominal!.Value,
                orcamento.ParcelaADeduzir!.Value,
                orcamento.AliquotaEfetiva!.Value,
                orcamento.ImpostoEstimado!.Value)
            : null);
}

public sealed record ClienteDoOrcamentoDto(int Id, string RazaoSocial, string Cnpj);

public sealed record ItemOrcamentoDto(string Descricao, int Quantidade, decimal ValorUnitario, decimal ValorTotal);

/// <param name="AliquotaNominal">Fração: 0,135 é 13,5%.</param>
/// <param name="AliquotaEfetiva">Fração com 6 casas.</param>
public sealed record TributacaoSimplesDto(
    AnexoSimples Anexo,
    decimal Rbt12,
    bool InicioDeAtividade,
    decimal? Folha12Meses,
    decimal? FatorR,
    int Faixa,
    decimal AliquotaNominal,
    decimal ParcelaADeduzir,
    decimal AliquotaEfetiva,
    decimal ImpostoEstimado);

public sealed record OrcamentoResumoDto(
    int Id,
    string Titulo,
    DateTime CriadoEm,
    int ClienteId,
    string RazaoSocial,
    RegimeTributario Regime,
    decimal ValorTotal,
    decimal? ImpostoEstimado)
{
    public static OrcamentoResumoDto De(Orcamento orcamento) => new(
        orcamento.Id,
        orcamento.Titulo,
        orcamento.CriadoEm,
        orcamento.ClienteId,
        orcamento.Cliente.RazaoSocial,
        orcamento.Regime,
        orcamento.ValorTotal,
        orcamento.ImpostoEstimado);
}
