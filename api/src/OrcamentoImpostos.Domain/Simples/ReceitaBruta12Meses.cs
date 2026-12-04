using OrcamentoImpostos.Domain.Comum;

namespace OrcamentoImpostos.Domain.Simples;

/// <summary>
/// RBT12 de empresa com menos de 12 meses de atividade, proporcional ao tempo de vida (LC 123/2006, art. 18, § 2º).
/// No primeiro mês, a receita do próprio mês vezes 12. Do 2º ao 12º, a média dos meses anteriores vezes 12.
/// </summary>
public static class ReceitaBruta12Meses
{
    public static decimal InicioDeAtividade(int mesesAnteriores, decimal receitaMesesAnteriores, decimal receitaDoMes)
    {
        if (mesesAnteriores is < 0 or > 11)
            throw new DomainException("mesesDeAtividade", "Informe de 0 a 11 meses completos de atividade.");
        if (receitaMesesAnteriores < 0)
            throw new DomainException("receitaAcumulada", "A receita acumulada não pode ser negativa.");
        if (receitaDoMes < 0) throw new DomainException("receitaDoMes", "A receita do mês não pode ser negativa.");
        if (mesesAnteriores == 0 && receitaMesesAnteriores > 0)
            throw new DomainException("receitaAcumulada", "No primeiro mês de atividade não há receita acumulada.");

        var rbt12 = mesesAnteriores == 0
            ? receitaDoMes * 12
            : receitaMesesAnteriores / mesesAnteriores * 12;

        return Dinheiro.Arredondar(rbt12);
    }
}
