using OrcamentoImpostos.Domain.Comum;
using OrcamentoImpostos.Domain.Simples;
using static OrcamentoImpostos.Tests.Dec;

namespace OrcamentoImpostos.Tests.Domain;

public class ReceitaBruta12MesesTests
{
    [Theory]
    [InlineData(0, "0", "15000", "180000")]
    [InlineData(0, "0", "0", "0")]
    [InlineData(1, "20000", "99999", "240000")]
    [InlineData(3, "90000", "0", "360000")]
    [InlineData(7, "100000", "0", "171428.57")]
    [InlineData(11, "440000", "0", "480000")]
    public void Proporcionaliza_pelos_meses_de_atividade(int meses, string acumulada, string doMes, string rbt12) =>
        Assert.Equal(D(rbt12), ReceitaBruta12Meses.InicioDeAtividade(meses, D(acumulada), D(doMes)));

    [Theory]
    [InlineData(-1, "0", "0", "mesesDeAtividade")]
    [InlineData(12, "0", "0", "mesesDeAtividade")]
    [InlineData(2, "-1", "0", "receitaAcumulada")]
    [InlineData(0, "0", "-1", "receitaDoMes")]
    [InlineData(0, "1000", "0", "receitaAcumulada")]
    public void Recusa_dados_incoerentes(int meses, string acumulada, string doMes, string campo)
    {
        var erro = Assert.Throws<DomainException>(() => ReceitaBruta12Meses.InicioDeAtividade(meses, D(acumulada), D(doMes)));
        Assert.Equal(campo, erro.Campo);
    }
}
