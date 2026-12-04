using Microsoft.AspNetCore.Diagnostics;
using OrcamentoImpostos.Application.Abstracoes;
using OrcamentoImpostos.Domain.Comum;

namespace OrcamentoImpostos.Api;

/// <summary>
/// Converte as exceções de regra em respostas HTTP. O corpo é sempre <c>{ error, fields? }</c>,
/// com <c>fields</c> apontando o campo recusado.
/// </summary>
public sealed class TratadorDeErros(ILogger<TratadorDeErros> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        var (status, corpo) = exception switch
        {
            DomainException e => (StatusCodes.Status400BadRequest, Erro(e.Message, e.Campo)),
            ValidacaoException e => (StatusCodes.Status400BadRequest, Erro(e.Message, e.Campo)),
            BadHttpRequestException => (StatusCodes.Status400BadRequest, Erro("Requisição inválida. Confira o JSON e os tipos dos campos.")),
            NaoEncontradoException e => (StatusCodes.Status404NotFound, Erro(e.Message)),
            ConflitoException e => (StatusCodes.Status409Conflict, Erro(e.Message)),
            _ => (StatusCodes.Status500InternalServerError, Erro("Erro inesperado.")),
        };

        if (status == StatusCodes.Status500InternalServerError) logger.LogError(exception, "Erro não tratado");

        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(corpo, cancellationToken);
        return true;
    }

    private static RespostaDeErro Erro(string mensagem, string? campo = null) =>
        new(mensagem, campo is null ? null : new Dictionary<string, string> { [campo] = mensagem });
}

public sealed record RespostaDeErro(string Error, Dictionary<string, string>? Fields);
