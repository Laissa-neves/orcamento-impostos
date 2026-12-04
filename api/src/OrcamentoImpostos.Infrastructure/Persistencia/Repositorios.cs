using Microsoft.EntityFrameworkCore;
using OrcamentoImpostos.Application.Abstracoes;
using OrcamentoImpostos.Domain.Clientes;
using OrcamentoImpostos.Domain.Orcamentos;

namespace OrcamentoImpostos.Infrastructure.Persistencia;

public sealed class ClienteRepository(AppDbContext db) : IClienteRepository
{
    public Task<Cliente?> ObterAsync(int id, CancellationToken cancellationToken) =>
        db.Clientes.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Cliente>> ListarAsync(CancellationToken cancellationToken) =>
        await db.Clientes.AsNoTracking().OrderBy(c => c.RazaoSocial).ToListAsync(cancellationToken);

    public Task<bool> ExisteCnpjAsync(Cnpj cnpj, CancellationToken cancellationToken) =>
        db.Clientes.AnyAsync(c => c.Cnpj == cnpj, cancellationToken);

    public Task<bool> TemOrcamentosAsync(int id, CancellationToken cancellationToken) =>
        db.Orcamentos.AnyAsync(o => o.ClienteId == id, cancellationToken);

    public async Task AdicionarAsync(Cliente cliente, CancellationToken cancellationToken)
    {
        db.Clientes.Add(cliente);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoverAsync(Cliente cliente, CancellationToken cancellationToken)
    {
        db.Clientes.Remove(cliente);
        await db.SaveChangesAsync(cancellationToken);
    }
}

public sealed class OrcamentoRepository(AppDbContext db) : IOrcamentoRepository
{
    public Task<Orcamento?> ObterAsync(int id, CancellationToken cancellationToken) =>
        db.Orcamentos.Include(o => o.Cliente).FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Orcamento>> ListarAsync(int? clienteId, CancellationToken cancellationToken)
    {
        var consulta = db.Orcamentos.AsNoTracking().Include(o => o.Cliente).AsQueryable();
        if (clienteId is not null) consulta = consulta.Where(o => o.ClienteId == clienteId);
        return await consulta.OrderByDescending(o => o.Id).Take(200).ToListAsync(cancellationToken);
    }

    public async Task AdicionarAsync(Orcamento orcamento, CancellationToken cancellationToken)
    {
        db.Orcamentos.Add(orcamento);
        await db.SaveChangesAsync(cancellationToken);
    }
}
