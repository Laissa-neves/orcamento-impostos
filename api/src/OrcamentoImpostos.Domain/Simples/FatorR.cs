using OrcamentoImpostos.Domain.Clientes;
using OrcamentoImpostos.Domain.Comum;

namespace OrcamentoImpostos.Domain.Simples;

/// <summary>
/// Fator R = folha de salários dos últimos 12 meses (com pró-labore e encargos) / RBT12.
/// A partir de 28%, a atividade é tributada no Anexo III; abaixo, no Anexo V (LC 123/2006, art. 18, § 5º-J e § 5º-M).
/// </summary>
public static class FatorR
{
    public const decimal Minimo = 0.28m;

    public static decimal Calcular(decimal folha12Meses, decimal rbt12)
    {
        if (folha12Meses < 0) throw new DomainException("folha12Meses", "A folha de salários não pode ser negativa.");
        if (rbt12 < 0) throw new DomainException("rbt12", "A receita bruta dos últimos 12 meses não pode ser negativa.");

        // sem receita a divisão não existe: com folha o fator é considerado 1, sem folha, 0,01
        if (rbt12 == 0) return folha12Meses > 0 ? 1m : 0.01m;

        return Math.Round(folha12Meses / rbt12, 4, MidpointRounding.AwayFromZero);
    }

    public static AnexoSimples Anexo(decimal fatorR) => fatorR >= Minimo ? AnexoSimples.III : AnexoSimples.V;
}
