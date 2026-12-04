using OrcamentoImpostos.Application.Abstracoes;

namespace OrcamentoImpostos.Application.Clientes;

public sealed record ExcluirClienteCommand(int Id) : ICommand<bool>;

public sealed class ExcluirClienteHandler(IClienteRepository clientes) : ICommandHandler<ExcluirClienteCommand, bool>
{
    public async Task<bool> Handle(ExcluirClienteCommand command, CancellationToken cancellationToken)
    {
        var cliente = await clientes.ObterAsync(command.Id, cancellationToken)
            ?? throw new NaoEncontradoException("Cliente não encontrado.");

        // orçamento é documento emitido: o cliente que tem algum fica
        if (await clientes.TemOrcamentosAsync(cliente.Id, cancellationToken))
            throw new ConflitoException("O cliente tem orçamentos e não pode ser excluído.");

        await clientes.RemoverAsync(cliente, cancellationToken);
        return true;
    }
}
