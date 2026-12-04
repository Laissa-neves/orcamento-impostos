using OrcamentoImpostos.Domain.Clientes;

namespace OrcamentoImpostos.Domain.Simples;

/// <summary>Resultado do cálculo para um anexo e um RBT12.</summary>
/// <param name="AliquotaEfetiva">Fração com 6 casas: 0,099720 é 9,972%.</param>
public sealed record AliquotaSimples(
    AnexoSimples Anexo,
    decimal Rbt12,
    FaixaSimples Faixa,
    decimal AliquotaEfetiva)
{
    public decimal ImpostoSobre(decimal valor) => Comum.Dinheiro.Arredondar(valor * AliquotaEfetiva);
}
