using OrcamentoImpostos.Domain.Clientes;
using OrcamentoImpostos.Domain.Comum;
using OrcamentoImpostos.Domain.Simples;
using static OrcamentoImpostos.Tests.Dec;

namespace OrcamentoImpostos.Tests.Domain;

public class CalculadoraSimplesTests
{
    // um RBT12 no meio de cada faixa; o esperado foi calculado à parte com
    // (RBT12 x nominal - parcela) / RBT12, arredondado em 6 casas
    [Theory]
    [InlineData(AnexoSimples.I, 1, "100000", "0.040000")]
    [InlineData(AnexoSimples.I, 2, "250000", "0.049240")]
    [InlineData(AnexoSimples.I, 3, "500000", "0.067280")]
    [InlineData(AnexoSimples.I, 4, "1000000", "0.084500")]
    [InlineData(AnexoSimples.I, 5, "2500000", "0.108080")]
    [InlineData(AnexoSimples.I, 6, "4000000", "0.095500")]
    [InlineData(AnexoSimples.II, 1, "100000", "0.045000")]
    [InlineData(AnexoSimples.II, 2, "250000", "0.054240")]
    [InlineData(AnexoSimples.II, 3, "500000", "0.072280")]
    [InlineData(AnexoSimples.II, 4, "1000000", "0.089500")]
    [InlineData(AnexoSimples.II, 5, "2500000", "0.112800")]
    [InlineData(AnexoSimples.II, 6, "4000000", "0.120000")]
    [InlineData(AnexoSimples.III, 1, "100000", "0.060000")]
    [InlineData(AnexoSimples.III, 2, "250000", "0.074560")]
    [InlineData(AnexoSimples.III, 3, "500000", "0.099720")]
    [InlineData(AnexoSimples.III, 4, "1000000", "0.124360")]
    [InlineData(AnexoSimples.III, 5, "2500000", "0.159744")]
    [InlineData(AnexoSimples.III, 6, "4000000", "0.168000")]
    [InlineData(AnexoSimples.IV, 1, "100000", "0.045000")]
    [InlineData(AnexoSimples.IV, 2, "250000", "0.057600")]
    [InlineData(AnexoSimples.IV, 3, "500000", "0.077160")]
    [InlineData(AnexoSimples.IV, 4, "1000000", "0.100220")]
    [InlineData(AnexoSimples.IV, 5, "2500000", "0.146488")]
    [InlineData(AnexoSimples.IV, 6, "4000000", "0.123000")]
    [InlineData(AnexoSimples.V, 1, "100000", "0.155000")]
    [InlineData(AnexoSimples.V, 2, "250000", "0.162000")]
    [InlineData(AnexoSimples.V, 3, "500000", "0.175200")]
    [InlineData(AnexoSimples.V, 4, "1000000", "0.187900")]
    [InlineData(AnexoSimples.V, 5, "2500000", "0.205160")]
    [InlineData(AnexoSimples.V, 6, "4000000", "0.170000")]
    public void Aliquota_efetiva_em_cada_faixa(AnexoSimples anexo, int faixa, string rbt12, string efetiva)
    {
        var resultado = CalculadoraSimples.Calcular(anexo, D(rbt12));
        Assert.Equal(faixa, resultado.Faixa.Numero);
        Assert.Equal(D(efetiva), resultado.AliquotaEfetiva);
    }

    public static TheoryData<AnexoSimples, string, int> Fronteiras()
    {
        var dados = new TheoryData<AnexoSimples, string, int>();
        (string Rbt12, int Faixa)[] pontos =
        [
            ("0.01", 1), ("180000", 1), ("180000.01", 2), ("360000", 2), ("360000.01", 3),
            ("720000", 3), ("720000.01", 4), ("1800000", 4), ("1800000.01", 5),
            ("3600000", 5), ("3600000.01", 6), ("4800000", 6),
        ];
        foreach (var anexo in Enum.GetValues<AnexoSimples>())
            foreach (var (rbt12, faixa) in pontos)
                dados.Add(anexo, rbt12, faixa);
        return dados;
    }

    [Theory]
    [MemberData(nameof(Fronteiras))]
    public void Fronteira_de_faixa_inclui_o_limite_superior(AnexoSimples anexo, string rbt12, int faixaEsperada) =>
        Assert.Equal(faixaEsperada, CalculadoraSimples.Calcular(anexo, D(rbt12)).Faixa.Numero);

    [Theory]
    [InlineData("180000", "0.040000", "180000.01", "0.040000")]
    [InlineData("360000", "0.056500", "360000.01", "0.056500")]
    [InlineData("720000", "0.075750", "720000.01", "0.075750")]
    public void Anexo_I_nao_salta_na_virada_das_primeiras_faixas(string limite, string efetivaNoLimite, string seguinte, string efetivaSeguinte)
    {
        Assert.Equal(D(efetivaNoLimite), CalculadoraSimples.Calcular(AnexoSimples.I, D(limite)).AliquotaEfetiva);
        Assert.Equal(D(efetivaSeguinte), CalculadoraSimples.Calcular(AnexoSimples.I, D(seguinte)).AliquotaEfetiva);
    }

    [Fact]
    public void Anexo_II_cai_ao_entrar_na_sexta_faixa()
    {
        // a tabela da lei tem esse degrau: 12,325% no fim da 5ª faixa e 10% no começo da 6ª
        Assert.Equal(0.123250m, CalculadoraSimples.Calcular(AnexoSimples.II, 3_600_000m).AliquotaEfetiva);
        Assert.Equal(0.100000m, CalculadoraSimples.Calcular(AnexoSimples.II, 3_600_000.01m).AliquotaEfetiva);
    }

    [Fact]
    public void Arredonda_a_aliquota_efetiva_em_seis_casas()
    {
        // (260.000 x 7,3% - 5.940) / 260.000 = 0,0501538...
        Assert.Equal(0.050154m, CalculadoraSimples.Calcular(AnexoSimples.I, 260_000m).AliquotaEfetiva);
    }

    [Theory]
    [InlineData(AnexoSimples.I, "0.04")]
    [InlineData(AnexoSimples.III, "0.06")]
    [InlineData(AnexoSimples.V, "0.155")]
    public void Rbt12_zero_usa_a_nominal_da_primeira_faixa(AnexoSimples anexo, string nominal)
    {
        var resultado = CalculadoraSimples.Calcular(anexo, 0m);
        Assert.Equal(1, resultado.Faixa.Numero);
        Assert.Equal(D(nominal), resultado.AliquotaEfetiva);
    }

    [Fact]
    public void Primeira_faixa_tem_efetiva_igual_a_nominal() =>
        Assert.Equal(0.06m, CalculadoraSimples.Calcular(AnexoSimples.III, 37_500m).AliquotaEfetiva);

    [Fact]
    public void Limite_de_4_8_milhoes_ainda_esta_no_simples()
    {
        Assert.False(CalculadoraSimples.AcimaDoLimite(4_800_000m));
        Assert.Equal(6, CalculadoraSimples.Calcular(AnexoSimples.I, 4_800_000m).Faixa.Numero);
    }

    [Theory]
    [InlineData("4800000.01")]
    [InlineData("5000000")]
    public void Acima_do_limite_fica_fora_do_simples(string rbt12)
    {
        Assert.True(CalculadoraSimples.AcimaDoLimite(D(rbt12)));
        var erro = Assert.Throws<DomainException>(() => CalculadoraSimples.Calcular(AnexoSimples.I, D(rbt12)));
        Assert.Equal("rbt12", erro.Campo);
    }

    [Fact]
    public void Rbt12_negativo_e_recusado() =>
        Assert.Throws<DomainException>(() => CalculadoraSimples.Calcular(AnexoSimples.I, -1m));

    [Fact]
    public void Anexo_inexistente_e_recusado() =>
        Assert.Throws<DomainException>(() => CalculadoraSimples.Calcular((AnexoSimples)9, 1000m));

    [Theory]
    [InlineData("10000", "997.20")]
    [InlineData("13200", "1316.30")]
    [InlineData("0.05", "0.00")]
    [InlineData("0.06", "0.01")]
    public void Imposto_e_o_valor_vezes_a_efetiva_em_centavos(string valor, string imposto)
    {
        var aliquota = CalculadoraSimples.Calcular(AnexoSimples.III, 500_000m);
        Assert.Equal(D(imposto), aliquota.ImpostoSobre(D(valor)));
    }
}
