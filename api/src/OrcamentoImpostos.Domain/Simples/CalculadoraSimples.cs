using OrcamentoImpostos.Domain.Clientes;
using OrcamentoImpostos.Domain.Comum;

namespace OrcamentoImpostos.Domain.Simples;

public static class CalculadoraSimples
{
    public const int CasasDaAliquotaEfetiva = 6;

    public static bool AcimaDoLimite(decimal rbt12) => rbt12 > TabelasSimplesNacional.LimiteReceitaBruta;

    /// <summary>
    /// Alíquota efetiva = (RBT12 x alíquota nominal - parcela a deduzir) / RBT12 (LC 123/2006, art. 18, § 1º-A).
    /// Com RBT12 zero a conta não fecha; vale a alíquota nominal da 1ª faixa, que é o limite da fórmula
    /// (a 1ª faixa não tem parcela a deduzir).
    /// </summary>
    public static AliquotaSimples Calcular(AnexoSimples anexo, decimal rbt12)
    {
        if (rbt12 < 0) throw new DomainException("rbt12", "A receita bruta dos últimos 12 meses não pode ser negativa.");
        if (AcimaDoLimite(rbt12))
            throw new DomainException(
                "rbt12",
                "Receita acima do limite do Simples Nacional (R$ 4.800.000,00). A empresa fica fora do regime.");

        var faixas = TabelasSimplesNacional.DoAnexo(anexo);
        var faixa = faixas.First(f => rbt12 <= f.ReceitaAte);

        var efetiva = rbt12 == 0
            ? faixa.AliquotaNominal
            : (rbt12 * faixa.AliquotaNominal - faixa.ParcelaADeduzir) / rbt12;

        return new AliquotaSimples(anexo, rbt12, faixa, Math.Round(efetiva, CasasDaAliquotaEfetiva, MidpointRounding.AwayFromZero));
    }
}
