namespace OrcamentoImpostos.Domain.Orcamentos;

/// <summary>Dados de faturamento que o cálculo do Simples precisa.</summary>
/// <param name="Rbt12">Receita bruta dos últimos 12 meses, já proporcional quando a empresa é nova.</param>
/// <param name="Folha12Meses">Folha de salários dos últimos 12 meses. Exigida só quando há Fator R.</param>
/// <param name="InicioDeAtividade">Se o RBT12 veio da regra de início de atividade.</param>
public sealed record ReceitaDoCliente(decimal Rbt12, decimal? Folha12Meses, bool InicioDeAtividade);
