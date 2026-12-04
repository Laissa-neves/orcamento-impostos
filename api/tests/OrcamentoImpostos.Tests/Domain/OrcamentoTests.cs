using OrcamentoImpostos.Domain.Clientes;
using OrcamentoImpostos.Domain.Comum;
using OrcamentoImpostos.Domain.Orcamentos;

namespace OrcamentoImpostos.Tests.Domain;

public class OrcamentoTests
{
    private static readonly DateTime Agora = new(2026, 12, 4, 12, 0, 0, DateTimeKind.Utc);

    private static Cliente Simples(AnexoSimples anexo, bool fatorR = false) =>
        Cliente.Criar("Clínica Ipê Amarelo Ltda", "88.630.944/0001-93", RegimeTributario.SimplesNacional, anexo, fatorR, Agora);

    private static Cliente Presumido() =>
        Cliente.Criar("Vale Azul Distribuidora Ltda", "27.093.104/0001-44", RegimeTributario.LucroPresumido, null, false, Agora);

    private static readonly NovoItem[] Itens = [new("Consulta", 4, 250m), new("Exame", 3, 1000m)];

    [Fact]
    public void Soma_os_itens_e_calcula_o_imposto_do_simples()
    {
        var orcamento = Orcamento.Criar(Simples(AnexoSimples.III), "Pacote de exames", Itens, new(500_000m, null, false), Agora);

        Assert.Equal([1000m, 3000m], orcamento.Itens.Select(i => i.ValorTotal));
        Assert.Equal(4000m, orcamento.ValorTotal);
        Assert.Equal(AnexoSimples.III, orcamento.Anexo);
        Assert.Equal(3, orcamento.Faixa);
        Assert.Equal(0.135m, orcamento.AliquotaNominal);
        Assert.Equal(17_640m, orcamento.ParcelaADeduzir);
        Assert.Equal(0.09972m, orcamento.AliquotaEfetiva);
        Assert.Equal(398.88m, orcamento.ImpostoEstimado);
        Assert.Null(orcamento.FatorR);
    }

    [Fact]
    public void Arredonda_cada_item_em_centavos()
    {
        var orcamento = Orcamento.Criar(Presumido(), "Material", [new("Parafuso", 3, 0.33m), new("Porca", 1, 0.01m)], null, Agora);
        Assert.Equal(1.00m, orcamento.ValorTotal);
        Assert.Equal(1.00m, Orcamento.SomarItens([new("Parafuso", 3, 0.33m), new("Porca", 1, 0.01m)]));
    }

    [Fact]
    public void Fora_do_simples_nao_estima_imposto()
    {
        var orcamento = Orcamento.Criar(Presumido(), "Material", Itens, null, Agora);
        Assert.Equal(RegimeTributario.LucroPresumido, orcamento.Regime);
        Assert.Null(orcamento.AliquotaEfetiva);
        Assert.Null(orcamento.ImpostoEstimado);
    }

    [Fact]
    public void Fora_do_simples_recusa_receita() =>
        AssertCampo("rbt12", () => Orcamento.Criar(Presumido(), "Material", Itens, new(100m, null, false), Agora));

    [Fact]
    public void Simples_exige_receita() =>
        AssertCampo("rbt12", () => Orcamento.Criar(Simples(AnexoSimples.I), "Venda", Itens, null, Agora));

    [Fact]
    public void Fator_R_alto_tributa_no_anexo_III()
    {
        var orcamento = Orcamento.Criar(Simples(AnexoSimples.V, fatorR: true), "Sistema", Itens, new(500_000m, 150_000m, false), Agora);
        Assert.Equal(0.30m, orcamento.FatorR);
        Assert.Equal(AnexoSimples.III, orcamento.Anexo);
        Assert.Equal(0.09972m, orcamento.AliquotaEfetiva);
        Assert.Equal(150_000m, orcamento.Folha12Meses);
    }

    [Fact]
    public void Fator_R_baixo_tributa_no_anexo_V()
    {
        var orcamento = Orcamento.Criar(Simples(AnexoSimples.III, fatorR: true), "Sistema", Itens, new(500_000m, 100_000m, false), Agora);
        Assert.Equal(0.20m, orcamento.FatorR);
        Assert.Equal(AnexoSimples.V, orcamento.Anexo);
        Assert.Equal(0.1752m, orcamento.AliquotaEfetiva);
        Assert.Equal(700.80m, orcamento.ImpostoEstimado);
    }

    [Fact]
    public void Fator_R_exige_a_folha() =>
        AssertCampo("folha12Meses", () =>
            Orcamento.Criar(Simples(AnexoSimples.V, fatorR: true), "Sistema", Itens, new(500_000m, null, false), Agora));

    [Fact]
    public void Folha_sem_fator_R_e_recusada() =>
        AssertCampo("folha12Meses", () =>
            Orcamento.Criar(Simples(AnexoSimples.III), "Sistema", Itens, new(500_000m, 10_000m, false), Agora));

    [Fact]
    public void Receita_acima_do_limite_e_recusada() =>
        AssertCampo("rbt12", () => Orcamento.Criar(Simples(AnexoSimples.I), "Venda", Itens, new(4_800_000.01m, null, false), Agora));

    [Fact]
    public void Guarda_a_origem_proporcional_do_rbt12() =>
        Assert.True(Orcamento.Criar(Simples(AnexoSimples.I), "Venda", Itens, new(48_000m, null, true), Agora).InicioDeAtividade);

    [Theory]
    [InlineData("", "titulo")]
    [InlineData("ab", "titulo")]
    public void Titulo_curto_e_recusado(string titulo, string campo) =>
        AssertCampo(campo, () => Orcamento.Criar(Presumido(), titulo, Itens, null, Agora));

    [Fact]
    public void Sem_itens_e_recusado() => AssertCampo("itens", () => Orcamento.Criar(Presumido(), "Vazio", [], null, Agora));

    [Fact]
    public void Mais_de_50_itens_e_recusado()
    {
        var itens = Enumerable.Range(1, 51).Select(i => new NovoItem($"Item {i}", 1, 1m)).ToList();
        AssertCampo("itens", () => Orcamento.Criar(Presumido(), "Muitos", itens, null, Agora));
    }

    [Theory]
    [InlineData("", 1, "10", "itens[1].descricao")]
    [InlineData("Item", 0, "10", "itens[1].quantidade")]
    [InlineData("Item", 100_001, "10", "itens[1].quantidade")]
    [InlineData("Item", 1, "0", "itens[1].valorUnitario")]
    [InlineData("Item", 1, "-5", "itens[1].valorUnitario")]
    [InlineData("Item", 1, "10.001", "itens[1].valorUnitario")]
    [InlineData("Item", 1, "10000000.01", "itens[1].valorUnitario")]
    public void Item_invalido_aponta_a_linha_e_o_campo(string descricao, int quantidade, string valor, string campo)
    {
        NovoItem[] itens = [new("Válido", 1, 1m), new(descricao, quantidade, Dec.D(valor))];
        AssertCampo(campo, () => Orcamento.Criar(Presumido(), "Com erro", itens, null, Agora));
    }

    private static void AssertCampo(string campo, Action acao) =>
        Assert.Equal(campo, Assert.Throws<DomainException>(acao).Campo);
}
