using OrcamentoImpostos.Application.Abstracoes;
using OrcamentoImpostos.Application.Simples;
using OrcamentoImpostos.Domain.Clientes;

namespace OrcamentoImpostos.Tests.Application;

public class SimuladorTests
{
    private static Task<SimulacaoDto> Simular(AnexoSimples anexo, decimal atual, decimal adicional) =>
        new SimularFaturamentoHandler().Handle(new(anexo, atual, adicional), CancellationToken.None);

    [Fact]
    public async Task Mostra_a_mudanca_de_faixa_e_de_aliquota()
    {
        var simulacao = await Simular(AnexoSimples.III, 300_000m, 200_000m);

        Assert.Equal(2, simulacao.Atual.Faixa);
        Assert.Equal(0.0808m, simulacao.Atual.AliquotaEfetiva);
        Assert.Equal(500_000m, simulacao.Projetado.Rbt12);
        Assert.Equal(3, simulacao.Projetado.Faixa);
        Assert.Equal(0.09972m, simulacao.Projetado.AliquotaEfetiva);
        Assert.True(simulacao.MudouDeFaixa);
        Assert.Equal(0.01892m, simulacao.DiferencaAliquotaEfetiva);
        Assert.Equal(19_944m, simulacao.ImpostoSobreAdicional);
        Assert.Equal(6, simulacao.Faixas.Count);
    }

    [Fact]
    public async Task Dentro_da_mesma_faixa_a_efetiva_ainda_sobe()
    {
        var simulacao = await Simular(AnexoSimples.I, 200_000m, 100_000m);
        Assert.False(simulacao.MudouDeFaixa);
        Assert.True(simulacao.DiferencaAliquotaEfetiva > 0);
    }

    [Fact]
    public async Task Projecao_acima_do_limite_sai_do_simples()
    {
        var simulacao = await Simular(AnexoSimples.I, 4_000_000m, 1_000_000m);

        Assert.True(simulacao.Projetado.AcimaDoLimite);
        Assert.True(simulacao.Projetado.AcimaDoSublimite);
        Assert.Null(simulacao.Projetado.Faixa);
        Assert.Null(simulacao.Projetado.AliquotaEfetiva);
        Assert.Null(simulacao.DiferencaAliquotaEfetiva);
        Assert.Null(simulacao.ImpostoSobreAdicional);
        Assert.True(simulacao.MudouDeFaixa);
    }

    [Fact]
    public async Task Avisa_quando_passa_do_sublimite()
    {
        var simulacao = await Simular(AnexoSimples.II, 3_000_000m, 700_000m);
        Assert.False(simulacao.Atual.AcimaDoSublimite);
        Assert.True(simulacao.Projetado.AcimaDoSublimite);
        Assert.False(simulacao.Projetado.AcimaDoLimite);
    }

    [Fact]
    public async Task Rbt12_zero_parte_da_primeira_faixa()
    {
        var simulacao = await Simular(AnexoSimples.V, 0m, 100_000m);
        Assert.Equal(0.155m, simulacao.Atual.AliquotaEfetiva);
        Assert.Equal(1, simulacao.Projetado.Faixa);
        Assert.False(simulacao.MudouDeFaixa);
    }

    [Theory]
    [InlineData(-1, 10, "rbt12Atual")]
    [InlineData(4_800_001, 10, "rbt12Atual")]
    [InlineData(100, 0, "faturamentoAdicional")]
    [InlineData(100, -5, "faturamentoAdicional")]
    [InlineData(100, 100_000_001, "faturamentoAdicional")]
    public async Task Recusa_entradas_invalidas(int atual, int adicional, string campo)
    {
        var erro = await Assert.ThrowsAsync<ValidacaoException>(() => Simular(AnexoSimples.I, atual, adicional));
        Assert.Equal(campo, erro.Campo);
    }

    [Fact]
    public async Task Anexo_inexistente_e_recusado() =>
        Assert.Equal("anexo", (await Assert.ThrowsAsync<ValidacaoException>(() => Simular((AnexoSimples)8, 1, 1))).Campo);

    [Fact]
    public async Task Lista_os_cinco_anexos_com_seis_faixas()
    {
        var anexos = await new ListarAnexosHandler().Handle(new(), CancellationToken.None);
        Assert.Equal(Enum.GetValues<AnexoSimples>(), anexos.Select(a => a.Anexo));
        Assert.All(anexos, a => Assert.Equal(6, a.Faixas.Count));
    }
}
