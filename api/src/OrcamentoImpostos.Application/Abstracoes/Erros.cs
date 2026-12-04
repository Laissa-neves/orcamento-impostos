namespace OrcamentoImpostos.Application.Abstracoes;

/// <summary>Entrada recusada antes de chegar ao domínio. Vira 400 na API.</summary>
public sealed class ValidacaoException(string campo, string mensagem) : Exception(mensagem)
{
    public string Campo { get; } = campo;
}

/// <summary>Registro inexistente. Vira 404 na API.</summary>
public sealed class NaoEncontradoException(string mensagem) : Exception(mensagem);

/// <summary>A operação conflita com o estado atual. Vira 409 na API.</summary>
public sealed class ConflitoException(string mensagem) : Exception(mensagem);
