using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OrcamentoImpostos.Application.Abstracoes;
using OrcamentoImpostos.Infrastructure.Pdf;
using OrcamentoImpostos.Infrastructure.Persistencia;

namespace OrcamentoImpostos.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var conexao = configuration.GetConnectionString("Banco")
            ?? throw new InvalidOperationException("Defina ConnectionStrings:Banco com a conexão do PostgreSQL.");

        services.AddDbContext<AppDbContext>(options => options.UseNpgsql(conexao));
        services.AddScoped<IClienteRepository, ClienteRepository>();
        services.AddScoped<IOrcamentoRepository, OrcamentoRepository>();
        services.AddSingleton<IRelogio, RelogioDoSistema>();
        services.AddSingleton<IGeradorPdfOrcamento, GeradorPdfOrcamento>();
        return services;
    }
}
