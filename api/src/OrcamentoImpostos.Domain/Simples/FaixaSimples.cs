namespace OrcamentoImpostos.Domain.Simples;

/// <param name="Numero">De 1 a 6.</param>
/// <param name="ReceitaDe">Início da faixa de RBT12, inclusivo.</param>
/// <param name="ReceitaAte">Fim da faixa de RBT12, inclusivo.</param>
/// <param name="AliquotaNominal">Fração: 0,04 é 4%.</param>
/// <param name="ParcelaADeduzir">Em reais.</param>
public sealed record FaixaSimples(int Numero, decimal ReceitaDe, decimal ReceitaAte, decimal AliquotaNominal, decimal ParcelaADeduzir);
