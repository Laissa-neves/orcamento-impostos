using Microsoft.EntityFrameworkCore;
using OrcamentoImpostos.Domain.Clientes;
using OrcamentoImpostos.Domain.Orcamentos;

namespace OrcamentoImpostos.Infrastructure.Persistencia;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Orcamento> Orcamentos => Set<Orcamento>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
}
