using OrcamentoImpostos.Application.Abstracoes;

namespace OrcamentoImpostos.Application.Orcamentos;

public sealed record ListarOrcamentosQuery(int? ClienteId = null) : IQuery<IReadOnlyList<OrcamentoResumoDto>>;

public sealed class ListarOrcamentosHandler(IOrcamentoRepository orcamentos)
    : IQueryHandler<ListarOrcamentosQuery, IReadOnlyList<OrcamentoResumoDto>>
{
    public async Task<IReadOnlyList<OrcamentoResumoDto>> Handle(ListarOrcamentosQuery query, CancellationToken cancellationToken) =>
        (await orcamentos.ListarAsync(query.ClienteId, cancellationToken)).Select(OrcamentoResumoDto.De).ToList();
}

public sealed record ObterOrcamentoQuery(int Id) : IQuery<OrcamentoDto>;

public sealed class ObterOrcamentoHandler(IOrcamentoRepository orcamentos) : IQueryHandler<ObterOrcamentoQuery, OrcamentoDto>
{
    public async Task<OrcamentoDto> Handle(ObterOrcamentoQuery query, CancellationToken cancellationToken)
    {
        var orcamento = await orcamentos.ObterAsync(query.Id, cancellationToken)
            ?? throw new NaoEncontradoException("Orçamento não encontrado.");
        return OrcamentoDto.De(orcamento);
    }
}

public sealed record GerarPdfOrcamentoQuery(int Id) : IQuery<ArquivoPdf>;

public sealed record ArquivoPdf(string Nome, byte[] Conteudo);

public sealed class GerarPdfOrcamentoHandler(IOrcamentoRepository orcamentos, IGeradorPdfOrcamento gerador)
    : IQueryHandler<GerarPdfOrcamentoQuery, ArquivoPdf>
{
    public async Task<ArquivoPdf> Handle(GerarPdfOrcamentoQuery query, CancellationToken cancellationToken)
    {
        var orcamento = await orcamentos.ObterAsync(query.Id, cancellationToken)
            ?? throw new NaoEncontradoException("Orçamento não encontrado.");
        return new ArquivoPdf($"orcamento-{orcamento.Id}.pdf", gerador.Gerar(OrcamentoDto.De(orcamento)));
    }
}
