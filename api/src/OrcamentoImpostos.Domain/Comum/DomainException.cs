namespace OrcamentoImpostos.Domain.Comum;

/// <summary>Regra de negócio violada. <see cref="Campo"/> aponta o dado que causou o erro, quando houver.</summary>
public sealed class DomainException(string campo, string mensagem) : Exception(mensagem)
{
    public string Campo { get; } = campo;
}
