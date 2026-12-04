using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace OrcamentoImpostos.Infrastructure.Persistencia;

// usado só pelo dotnet ef para gerar migrations, sem precisar de banco rodando
public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql("Host=localhost;Database=orcamento;Username=orcamento;Password=orcamento")
            .Options);
}
