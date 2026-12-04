using OrcamentoImpostos.Application.Abstracoes;
using OrcamentoImpostos.Domain.Clientes;
using OrcamentoImpostos.Domain.Simples;

namespace OrcamentoImpostos.Application.Simples;

public sealed record ListarAnexosQuery : IQuery<IReadOnlyList<AnexoDto>>;

public sealed record AnexoDto(AnexoSimples Anexo, IReadOnlyList<FaixaDto> Faixas);

public sealed class ListarAnexosHandler : IQueryHandler<ListarAnexosQuery, IReadOnlyList<AnexoDto>>
{
    public Task<IReadOnlyList<AnexoDto>> Handle(ListarAnexosQuery query, CancellationToken cancellationToken)
    {
        IReadOnlyList<AnexoDto> anexos = Enum.GetValues<AnexoSimples>()
            .Select(anexo => new AnexoDto(anexo, TabelasSimplesNacional.DoAnexo(anexo).Select(FaixaDto.De).ToList()))
            .ToList();
        return Task.FromResult(anexos);
    }
}
