using OrcamentoImpostos.Application.Abstracoes;
using OrcamentoImpostos.Application.Simples;
using OrcamentoImpostos.Domain.Clientes;

namespace OrcamentoImpostos.Api.Endpoints;

public static class SimplesEndpoints
{
    public static void MapSimples(this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("/simples").WithTags("Simples Nacional");

        grupo.MapGet("/anexos", (IQueryHandler<ListarAnexosQuery, IReadOnlyList<AnexoDto>> handler, CancellationToken ct) =>
                handler.Handle(new ListarAnexosQuery(), ct))
            .WithSummary("Faixas, alíquotas nominais e parcelas a deduzir dos Anexos I a V");

        grupo.MapGet("/simulacao", (
                    AnexoSimples anexo,
                    decimal rbt12Atual,
                    decimal faturamentoAdicional,
                    IQueryHandler<SimularFaturamentoQuery, SimulacaoDto> handler,
                    CancellationToken ct) =>
                handler.Handle(new SimularFaturamentoQuery(anexo, rbt12Atual, faturamentoAdicional), ct))
            .WithSummary("E se eu faturar X a mais? Compara faixa e alíquota efetiva de hoje com as do RBT12 somado a X")
            .Produces<RespostaDeErro>(StatusCodes.Status400BadRequest);
    }
}
