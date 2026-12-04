using OrcamentoImpostos.Domain.Clientes;
using OrcamentoImpostos.Domain.Comum;

namespace OrcamentoImpostos.Tests.Domain;

public class ClienteTests
{
    private static readonly DateTime Agora = new(2026, 12, 4, 12, 0, 0, DateTimeKind.Utc);

    private static Cliente Criar(
        RegimeTributario regime = RegimeTributario.SimplesNacional,
        AnexoSimples? anexo = AnexoSimples.I,
        bool fatorR = false,
        string razao = "Padaria Trigo Dourado Ltda",
        string cnpj = "70.513.218/0001-25") =>
        Cliente.Criar(razao, cnpj, regime, anexo, fatorR, Agora);

    [Fact]
    public void Cria_cliente_do_simples_com_anexo()
    {
        var cliente = Criar(razao: "  Padaria Trigo Dourado Ltda  ");
        Assert.Equal("Padaria Trigo Dourado Ltda", cliente.RazaoSocial);
        Assert.Equal("70513218000125", cliente.Cnpj.Valor);
        Assert.Equal(AnexoSimples.I, cliente.Anexo);
        Assert.Equal(Agora, cliente.CriadoEm);
    }

    [Theory]
    [InlineData(AnexoSimples.III)]
    [InlineData(AnexoSimples.V)]
    public void Fator_R_vale_para_os_anexos_III_e_V(AnexoSimples anexo) =>
        Assert.True(Criar(anexo: anexo, fatorR: true).SujeitoAoFatorR);

    [Theory]
    [InlineData(AnexoSimples.I)]
    [InlineData(AnexoSimples.II)]
    [InlineData(AnexoSimples.IV)]
    public void Fator_R_nao_vale_para_os_outros_anexos(AnexoSimples anexo) =>
        AssertCampo("sujeitoAoFatorR", () => Criar(anexo: anexo, fatorR: true));

    [Fact]
    public void Simples_sem_anexo_e_recusado() => AssertCampo("anexo", () => Criar(anexo: null));

    [Fact]
    public void Anexo_fora_da_lista_e_recusado() => AssertCampo("anexo", () => Criar(anexo: (AnexoSimples)6));

    [Theory]
    [InlineData(RegimeTributario.LucroPresumido)]
    [InlineData(RegimeTributario.LucroReal)]
    public void Fora_do_simples_nao_tem_anexo(RegimeTributario regime)
    {
        Assert.Null(Criar(regime, anexo: null).Anexo);
        AssertCampo("anexo", () => Criar(regime, anexo: AnexoSimples.I));
        AssertCampo("sujeitoAoFatorR", () => Criar(regime, anexo: null, fatorR: true));
    }

    [Fact]
    public void Regime_desconhecido_e_recusado() => AssertCampo("regime", () => Criar((RegimeTributario)0, anexo: null));

    [Theory]
    [InlineData("")]
    [InlineData("  ab ")]
    public void Razao_social_curta_e_recusada(string razao) => AssertCampo("razaoSocial", () => Criar(razao: razao));

    [Fact]
    public void Razao_social_longa_e_recusada() => AssertCampo("razaoSocial", () => Criar(razao: new string('a', 151)));

    [Fact]
    public void Cnpj_invalido_e_recusado() => AssertCampo("cnpj", () => Criar(cnpj: "70.513.218/0001-26"));

    private static void AssertCampo(string campo, Action acao) =>
        Assert.Equal(campo, Assert.Throws<DomainException>(acao).Campo);
}
