using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using OrcamentoImpostos.Application.Abstracoes;
using OrcamentoImpostos.Infrastructure.Persistencia;

namespace OrcamentoImpostos.Tests;

/// <summary>SQLite em memória com o modelo do EF Core. Vive enquanto a conexão estiver aberta.</summary>
public sealed class BancoEmMemoria : IDisposable
{
    private readonly SqliteConnection _conexao = new("DataSource=:memory:");

    public BancoEmMemoria()
    {
        _conexao.Open();
        using var db = NovoContexto();
        db.Database.EnsureCreated();
    }

    // um contexto novo por operação, como em cada requisição da API
    public AppDbContext NovoContexto() =>
        new(new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_conexao).Options);

    public void Dispose() => _conexao.Dispose();
}

public sealed class RelogioFixo : IRelogio
{
    public DateTime Agora { get; set; } = new(2026, 12, 4, 15, 0, 0, DateTimeKind.Utc);
}
