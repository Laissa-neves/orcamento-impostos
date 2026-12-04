using OrcamentoImpostos.Application.Abstracoes;
using OrcamentoImpostos.Application.Orcamentos;

namespace OrcamentoImpostos.Api.Endpoints;

public static class OrcamentosEndpoints
{
    public static void MapOrcamentos(this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("/orcamentos").WithTags("Orçamentos");

        grupo.MapGet("/", (int? clienteId, IQueryHandler<ListarOrcamentosQuery, IReadOnlyList<OrcamentoResumoDto>> handler, CancellationToken ct) =>
                handler.Handle(new ListarOrcamentosQuery(clienteId), ct))
            .WithSummary("Últimos 200 orçamentos, do mais novo para o mais antigo");

        grupo.MapGet("/{id:int}", (int id, IQueryHandler<ObterOrcamentoQuery, OrcamentoDto> handler, CancellationToken ct) =>
                handler.Handle(new ObterOrcamentoQuery(id), ct))
            .WithSummary("Um orçamento com itens e imposto estimado")
            .Produces<RespostaDeErro>(StatusCodes.Status404NotFound);

        grupo.MapPost("/", async (CriarOrcamentoCommand command, ICommandHandler<CriarOrcamentoCommand, OrcamentoDto> handler, CancellationToken ct) =>
            {
                var orcamento = await handler.Handle(command, ct);
                return Results.Created($"/orcamentos/{orcamento.Id}", orcamento);
            })
            .WithSummary("Cria um orçamento. Para cliente do Simples, informe rbt12 ou inicioDeAtividade, e folha12Meses se houver Fator R")
            .Produces<OrcamentoDto>(StatusCodes.Status201Created)
            .Produces<RespostaDeErro>(StatusCodes.Status400BadRequest);

        grupo.MapGet("/{id:int}/pdf", async (int id, IQueryHandler<GerarPdfOrcamentoQuery, ArquivoPdf> handler, CancellationToken ct) =>
            {
                var pdf = await handler.Handle(new GerarPdfOrcamentoQuery(id), ct);
                return Results.File(pdf.Conteudo, "application/pdf", pdf.Nome);
            })
            .WithSummary("Orçamento em PDF")
            .Produces(StatusCodes.Status200OK, contentType: "application/pdf")
            .Produces<RespostaDeErro>(StatusCodes.Status404NotFound);
    }
}
