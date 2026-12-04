using OrcamentoImpostos.Application.Abstracoes;

namespace OrcamentoImpostos.Application.Clientes;

public sealed record ListarClientesQuery : IQuery<IReadOnlyList<ClienteDto>>;

public sealed class ListarClientesHandler(IClienteRepository clientes)
    : IQueryHandler<ListarClientesQuery, IReadOnlyList<ClienteDto>>
{
    public async Task<IReadOnlyList<ClienteDto>> Handle(ListarClientesQuery query, CancellationToken cancellationToken) =>
        (await clientes.ListarAsync(cancellationToken)).Select(ClienteDto.De).ToList();
}

public sealed record ObterClienteQuery(int Id) : IQuery<ClienteDto>;

public sealed class ObterClienteHandler(IClienteRepository clientes) : IQueryHandler<ObterClienteQuery, ClienteDto>
{
    public async Task<ClienteDto> Handle(ObterClienteQuery query, CancellationToken cancellationToken)
    {
        var cliente = await clientes.ObterAsync(query.Id, cancellationToken)
            ?? throw new NaoEncontradoException("Cliente não encontrado.");
        return ClienteDto.De(cliente);
    }
}
