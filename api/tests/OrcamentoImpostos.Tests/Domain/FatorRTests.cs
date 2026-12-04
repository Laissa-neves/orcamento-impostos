using OrcamentoImpostos.Domain.Clientes;
using OrcamentoImpostos.Domain.Comum;
using OrcamentoImpostos.Domain.Simples;
using static OrcamentoImpostos.Tests.Dec;

namespace OrcamentoImpostos.Tests.Domain;

public class FatorRTests
{
    [Theory]
    [InlineData("150000", "500000", "0.3", AnexoSimples.III)]
    [InlineData("140000", "500000", "0.28", AnexoSimples.III)]
    [InlineData("139950", "500000", "0.2799", AnexoSimples.V)]
    [InlineData("100000", "500000", "0.2", AnexoSimples.V)]
    [InlineData("0", "500000", "0", AnexoSimples.V)]
    public void Fator_de_28_por_cento_ou_mais_vai_para_o_anexo_III(string folha, string rbt12, string fator, AnexoSimples anexo)
    {
        var calculado = FatorR.Calcular(D(folha), D(rbt12));
        Assert.Equal(D(fator), calculado);
        Assert.Equal(anexo, FatorR.Anexo(calculado));
    }

    [Fact]
    public void Arredonda_o_fator_em_quatro_casas()
    {
        // 139.990 / 500.000 = 0,27998, que arredonda para 0,28
        Assert.Equal(0.28m, FatorR.Calcular(139_990m, 500_000m));
    }

    [Fact]
    public void Sem_receita_e_com_folha_o_fator_e_1() => Assert.Equal(1m, FatorR.Calcular(10_000m, 0m));

    [Fact]
    public void Sem_receita_e_sem_folha_o_fator_e_0_01()
    {
        Assert.Equal(0.01m, FatorR.Calcular(0m, 0m));
        Assert.Equal(AnexoSimples.V, FatorR.Anexo(0.01m));
    }

    [Theory]
    [InlineData("-1", "100")]
    [InlineData("100", "-1")]
    public void Valores_negativos_sao_recusados(string folha, string rbt12) =>
        Assert.Throws<DomainException>(() => FatorR.Calcular(D(folha), D(rbt12)));
}
