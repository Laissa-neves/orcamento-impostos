using Microsoft.EntityFrameworkCore;
using OrcamentoImpostos.Domain.Clientes;
using OrcamentoImpostos.Infrastructure.Persistencia;

namespace OrcamentoImpostos.Tests.Infrastructure;

public sealed class PersistenciaTests : IDisposable
{
    private readonly BancoEmMemoria _banco = new();
    private readonly DateTime _agora = new(2026, 12, 4, 15, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task Dados_de_exemplo_entram_uma_vez_so()
    {
        using (var db = _banco.NovoContexto()) await InicializadorDoBanco.InicializarAsync(db, _agora);
        using (var db = _banco.NovoContexto()) await InicializadorDoBanco.InicializarAsync(db, _agora);

        using var leitura = _banco.NovoContexto();
        Assert.Equal(6, await leitura.Clientes.CountAsync());
        Assert.Equal(3, await leitura.Orcamentos.CountAsync());
    }

    [Fact]
    public async Task Orcamento_de_exemplo_com_fator_r_sai_no_anexo_III()
    {
        using (var db = _banco.NovoContexto()) await InicializadorDoBanco.InicializarAsync(db, _agora);

        using var leitura = _banco.NovoContexto();
        var site = await leitura.Orcamentos.SingleAsync(o => o.Titulo == "Site institucional com hospedagem");
        Assert.Equal(13_200m, site.ValorTotal);
        Assert.Equal(0.3m, site.FatorR);
        Assert.Equal(AnexoSimples.III, site.Anexo);
        Assert.Equal(1_316.30m, site.ImpostoEstimado);
        Assert.Equal(2, site.Itens.Count);
    }

    [Fact]
    public async Task Cnpj_e_gravado_sem_mascara_e_volta_como_valor()
    {
        using (var db = _banco.NovoContexto())
        {
            db.Clientes.Add(Cliente.Criar("Horizonte Sete Engenharia S.A.", "qm.7r2.k5t/0001-16", RegimeTributario.LucroReal, null, false, _agora));
            await db.SaveChangesAsync();
        }

        using var leitura = _banco.NovoContexto();
        var gravado = await leitura.Database.SqlQueryRaw<string>("SELECT cnpj AS Value FROM clientes").SingleAsync();
        Assert.Equal("QM7R2K5T000116", gravado);
        Assert.Equal("QM.7R2.K5T/0001-16", (await leitura.Clientes.SingleAsync()).Cnpj.Formatado);
    }

    [Fact]
    public async Task Cnpj_repetido_e_barrado_pelo_indice_unico()
    {
        using var db = _banco.NovoContexto();
        db.Clientes.Add(Cliente.Criar("Primeira Ltda", "70.513.218/0001-25", RegimeTributario.LucroReal, null, false, _agora));
        db.Clientes.Add(Cliente.Criar("Segunda Ltda", "70513218000125", RegimeTributario.LucroReal, null, false, _agora));
        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

    public void Dispose() => _banco.Dispose();
}
