using Microsoft.EntityFrameworkCore;
using OrcamentoImpostos.Domain.Clientes;
using OrcamentoImpostos.Domain.Orcamentos;

namespace OrcamentoImpostos.Infrastructure.Persistencia;

public static class InicializadorDoBanco
{
    /// <summary>Aplica as migrations (no PostgreSQL) e grava os dados de exemplo se o banco estiver vazio.</summary>
    public static async Task InicializarAsync(AppDbContext db, DateTime agora, CancellationToken cancellationToken = default)
    {
        if (db.Database.IsNpgsql()) await db.Database.MigrateAsync(cancellationToken);
        else await db.Database.EnsureCreatedAsync(cancellationToken);

        if (await db.Clientes.AnyAsync(cancellationToken)) return;

        var clientes = DadosDeExemplo.Clientes(agora);
        db.Clientes.AddRange(clientes);
        db.Orcamentos.AddRange(DadosDeExemplo.Orcamentos(clientes, agora));
        await db.SaveChangesAsync(cancellationToken);
    }
}

/// <summary>Empresas e CNPJs inventados. Os CNPJs só têm dígitos verificadores válidos.</summary>
public static class DadosDeExemplo
{
    public static List<Cliente> Clientes(DateTime agora) =>
    [
        Cliente.Criar("Padaria Trigo Dourado Ltda", "70.513.218/0001-25", RegimeTributario.SimplesNacional, AnexoSimples.I, false, agora),
        Cliente.Criar("Oficina Ferro e Forma Ltda", "83.528.505/0001-50", RegimeTributario.SimplesNacional, AnexoSimples.II, false, agora),
        Cliente.Criar("Clínica Ipê Amarelo Ltda", "88.630.944/0001-93", RegimeTributario.SimplesNacional, AnexoSimples.III, false, agora),
        Cliente.Criar("Pixel Norte Tecnologia Ltda", "19.526.907/0001-17", RegimeTributario.SimplesNacional, AnexoSimples.V, true, agora),
        Cliente.Criar("Vale Azul Distribuidora Ltda", "27.093.104/0001-44", RegimeTributario.LucroPresumido, null, false, agora),
        Cliente.Criar("Horizonte Sete Engenharia S.A.", "QM.7R2.K5T/0001-16", RegimeTributario.LucroReal, null, false, agora),
    ];

    public static List<Orcamento> Orcamentos(IReadOnlyList<Cliente> clientes, DateTime agora)
    {
        var padaria = clientes.Single(c => c.RazaoSocial.StartsWith("Padaria"));
        var pixel = clientes.Single(c => c.RazaoSocial.StartsWith("Pixel"));
        var distribuidora = clientes.Single(c => c.RazaoSocial.StartsWith("Vale Azul"));

        return
        [
            Orcamento.Criar(
                pixel,
                "Site institucional com hospedagem",
                [new NovoItem("Desenvolvimento do site", 1, 12_000m), new NovoItem("Hospedagem por 12 meses", 1, 1_200m)],
                new ReceitaDoCliente(Rbt12: 500_000m, Folha12Meses: 150_000m, InicioDeAtividade: false),
                agora),
            Orcamento.Criar(
                padaria,
                "Salgados e bolos para evento",
                [new NovoItem("Salgado assado", 300, 2.50m), new NovoItem("Bolo decorado de 3 kg", 2, 180m)],
                new ReceitaDoCliente(Rbt12: 260_000m, Folha12Meses: null, InicioDeAtividade: false),
                agora),
            Orcamento.Criar(
                distribuidora,
                "Material de escritório do trimestre",
                [new NovoItem("Resma de papel A4", 40, 27.90m), new NovoItem("Caneta esferográfica, caixa com 50", 6, 42.00m)],
                null,
                agora),
        ];
    }
}
