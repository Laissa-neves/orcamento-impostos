using Microsoft.Extensions.DependencyInjection;
using OrcamentoImpostos.Application.Abstracoes;

namespace OrcamentoImpostos.Application;

public static class DependencyInjection
{
    /// <summary>Registra todo handler de command e de query deste assembly.</summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var abertos = new[] { typeof(ICommandHandler<,>), typeof(IQueryHandler<,>) };

        var registros =
            from tipo in typeof(DependencyInjection).Assembly.GetTypes()
            where tipo is { IsClass: true, IsAbstract: false }
            from contrato in tipo.GetInterfaces()
            where contrato.IsGenericType && abertos.Contains(contrato.GetGenericTypeDefinition())
            select (contrato, tipo);

        foreach (var (contrato, tipo) in registros) services.AddScoped(contrato, tipo);
        return services;
    }
}
