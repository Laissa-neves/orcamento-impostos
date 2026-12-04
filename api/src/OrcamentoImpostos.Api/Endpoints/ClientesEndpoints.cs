using OrcamentoImpostos.Application.Abstracoes;
using OrcamentoImpostos.Application.Clientes;

namespace OrcamentoImpostos.Api.Endpoints;

public static class ClientesEndpoints
{
    public static void MapClientes(this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("/clientes").WithTags("Clientes");

        grupo.MapGet("/", (IQueryHandler<ListarClientesQuery, IReadOnlyList<ClienteDto>> handler, CancellationToken ct) =>
                handler.Handle(new ListarClientesQuery(), ct))
            .WithSummary("Lista os clientes em ordem de razão social");

        grupo.MapGet("/{id:int}", (int id, IQueryHandler<ObterClienteQuery, ClienteDto> handler, CancellationToken ct) =>
                handler.Handle(new ObterClienteQuery(id), ct))
            .WithSummary("Um cliente")
            .Produces<RespostaDeErro>(StatusCodes.Status404NotFound);

        grupo.MapPost("/", async (CriarClienteCommand command, ICommandHandler<CriarClienteCommand, ClienteDto> handler, CancellationToken ct) =>
            {
                var cliente = await handler.Handle(command, ct);
                return Results.Created($"/clientes/{cliente.Id}", cliente);
            })
            .WithSummary("Cadastra um cliente. CNPJ com ou sem máscara; anexo só no Simples Nacional")
            .Produces<ClienteDto>(StatusCodes.Status201Created)
            .Produces<RespostaDeErro>(StatusCodes.Status400BadRequest);

        grupo.MapDelete("/{id:int}", async (int id, ICommandHandler<ExcluirClienteCommand, bool> handler, CancellationToken ct) =>
            {
                await handler.Handle(new ExcluirClienteCommand(id), ct);
                return Results.NoContent();
            })
            .WithSummary("Exclui um cliente sem orçamentos")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<RespostaDeErro>(StatusCodes.Status404NotFound)
            .Produces<RespostaDeErro>(StatusCodes.Status409Conflict);
    }
}
