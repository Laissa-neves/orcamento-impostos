using OrcamentoImpostos.Domain.Clientes;
using OrcamentoImpostos.Domain.Simples;
using static OrcamentoImpostos.Tests.Dec;

namespace OrcamentoImpostos.Tests.Domain;

// confere cada faixa com a tabela da LC 123/2006 na redação da LC 155/2016
public class TabelasSimplesTests
{
    [Theory]
    [InlineData(AnexoSimples.I, 1, "0.04", "0")]
    [InlineData(AnexoSimples.I, 2, "0.073", "5940")]
    [InlineData(AnexoSimples.I, 3, "0.095", "13860")]
    [InlineData(AnexoSimples.I, 4, "0.107", "22500")]
    [InlineData(AnexoSimples.I, 5, "0.143", "87300")]
    [InlineData(AnexoSimples.I, 6, "0.19", "378000")]
    [InlineData(AnexoSimples.II, 1, "0.045", "0")]
    [InlineData(AnexoSimples.II, 2, "0.078", "5940")]
    [InlineData(AnexoSimples.II, 3, "0.10", "13860")]
    [InlineData(AnexoSimples.II, 4, "0.112", "22500")]
    [InlineData(AnexoSimples.II, 5, "0.147", "85500")]
    [InlineData(AnexoSimples.II, 6, "0.30", "720000")]
    [InlineData(AnexoSimples.III, 1, "0.06", "0")]
    [InlineData(AnexoSimples.III, 2, "0.112", "9360")]
    [InlineData(AnexoSimples.III, 3, "0.135", "17640")]
    [InlineData(AnexoSimples.III, 4, "0.16", "35640")]
    [InlineData(AnexoSimples.III, 5, "0.21", "125640")]
    [InlineData(AnexoSimples.III, 6, "0.33", "648000")]
    [InlineData(AnexoSimples.IV, 1, "0.045", "0")]
    [InlineData(AnexoSimples.IV, 2, "0.09", "8100")]
    [InlineData(AnexoSimples.IV, 3, "0.102", "12420")]
    [InlineData(AnexoSimples.IV, 4, "0.14", "39780")]
    [InlineData(AnexoSimples.IV, 5, "0.22", "183780")]
    [InlineData(AnexoSimples.IV, 6, "0.33", "828000")]
    [InlineData(AnexoSimples.V, 1, "0.155", "0")]
    [InlineData(AnexoSimples.V, 2, "0.18", "4500")]
    [InlineData(AnexoSimples.V, 3, "0.195", "9900")]
    [InlineData(AnexoSimples.V, 4, "0.205", "17100")]
    [InlineData(AnexoSimples.V, 5, "0.23", "62100")]
    [InlineData(AnexoSimples.V, 6, "0.305", "540000")]
    public void Faixa_tem_aliquota_nominal_e_parcela_da_lei(AnexoSimples anexo, int numero, string nominal, string deducao)
    {
        var faixa = TabelasSimplesNacional.DoAnexo(anexo)[numero - 1];
        Assert.Equal(numero, faixa.Numero);
        Assert.Equal(D(nominal), faixa.AliquotaNominal);
        Assert.Equal(D(deducao), faixa.ParcelaADeduzir);
    }

    [Fact]
    public void Todo_anexo_tem_seis_faixas_continuas_ate_o_limite()
    {
        foreach (var anexo in Enum.GetValues<AnexoSimples>())
        {
            var faixas = TabelasSimplesNacional.DoAnexo(anexo);
            Assert.Equal(6, faixas.Count);
            Assert.Equal(0m, faixas[0].ReceitaDe);
            Assert.Equal(0m, faixas[0].ParcelaADeduzir);
            for (var i = 1; i < faixas.Count; i++) Assert.Equal(faixas[i - 1].ReceitaAte + 0.01m, faixas[i].ReceitaDe);
            Assert.Equal(TabelasSimplesNacional.LimiteReceitaBruta, faixas[^1].ReceitaAte);
        }
    }

    [Fact]
    public void Limites_das_faixas_sao_os_mesmos_em_todos_os_anexos()
    {
        decimal[] esperado = [180_000m, 360_000m, 720_000m, 1_800_000m, 3_600_000m, 4_800_000m];
        foreach (var anexo in Enum.GetValues<AnexoSimples>())
            Assert.Equal(esperado, TabelasSimplesNacional.DoAnexo(anexo).Select(f => f.ReceitaAte));
    }
}
