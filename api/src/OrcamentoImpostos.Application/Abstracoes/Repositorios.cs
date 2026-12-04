using OrcamentoImpostos.Domain.Clientes;
using OrcamentoImpostos.Domain.Orcamentos;

namespace OrcamentoImpostos.Application.Abstracoes;

public interface IClienteRepository
{
    Task<Cliente?> ObterAsync(int id, CancellationToken cancellationToken);
    Task<IReadOnlyList<Cliente>> ListarAsync(CancellationToken cancellationToken);
    Task<bool> ExisteCnpjAsync(Cnpj cnpj, CancellationToken cancellationToken);
    Task<bool> TemOrcamentosAsync(int id, CancellationToken cancellationToken);
    Task AdicionarAsync(Cliente cliente, CancellationToken cancellationToken);
    Task RemoverAsync(Cliente cliente, CancellationToken cancellationToken);
}

public interface IOrcamentoRepository
{
    Task<Orcamento?> ObterAsync(int id, CancellationToken cancellationToken);
    Task<IReadOnlyList<Orcamento>> ListarAsync(int? clienteId, CancellationToken cancellationToken);
    Task AdicionarAsync(Orcamento orcamento, CancellationToken cancellationToken);
}
