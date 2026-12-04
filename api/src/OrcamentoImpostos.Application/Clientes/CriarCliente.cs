using OrcamentoImpostos.Application.Abstracoes;
using OrcamentoImpostos.Domain.Clientes;

namespace OrcamentoImpostos.Application.Clientes;

public sealed record CriarClienteCommand(
    string RazaoSocial,
    string Cnpj,
    RegimeTributario Regime,
    AnexoSimples? Anexo,
    bool SujeitoAoFatorR) : ICommand<ClienteDto>;

public sealed class CriarClienteHandler(IClienteRepository clientes, IRelogio relogio)
    : ICommandHandler<CriarClienteCommand, ClienteDto>
{
    public async Task<ClienteDto> Handle(CriarClienteCommand command, CancellationToken cancellationToken)
    {
        var cliente = Cliente.Criar(
            command.RazaoSocial,
            command.Cnpj,
            command.Regime,
            command.Anexo,
            command.SujeitoAoFatorR,
            relogio.Agora);

        if (await clientes.ExisteCnpjAsync(cliente.Cnpj, cancellationToken))
            throw new ValidacaoException("cnpj", "Já existe um cliente com este CNPJ.");

        await clientes.AdicionarAsync(cliente, cancellationToken);
        return ClienteDto.De(cliente);
    }
}
