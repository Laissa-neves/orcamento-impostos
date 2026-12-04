using OrcamentoImpostos.Application.Abstracoes;
using OrcamentoImpostos.Application.Orcamentos;
using OrcamentoImpostos.Domain.Clientes;
using OrcamentoImpostos.Domain.Comum;
using OrcamentoImpostos.Domain.Orcamentos;
using OrcamentoImpostos.Infrastructure.Pdf;
using OrcamentoImpostos.Infrastructure.Persistencia;

namespace OrcamentoImpostos.Tests.Application;

public sealed class OrcamentoHandlersTests : IDisposable
{
    private readonly BancoEmMemoria _banco = new();
    private readonly RelogioFixo _relogio = new();
    private readonly NovoItem[] _itens = [new("Consulta", 4, 250m), new("Exame", 3, 1000m)];

    private int ClienteNovo(RegimeTributario regime, AnexoSimples? anexo, bool fatorR = false)
    {
        using var db = _banco.NovoContexto();
        var cnpj = regime == RegimeTributario.SimplesNacional ? "88.630.944/0001-93" : "27.093.104/0001-44";
        var cliente = Cliente.Criar("Cliente de teste", cnpj, regime, anexo, fatorR, _relogio.Agora);
        db.Clientes.Add(cliente);
        db.SaveChanges();
        return cliente.Id;
    }

    private async Task<OrcamentoDto> Criar(CriarOrcamentoCommand command)
    {
        using var db = _banco.NovoContexto();
        var handler = new CriarOrcamentoHandler(new ClienteRepository(db), new OrcamentoRepository(db), _relogio);
        return await handler.Handle(command, CancellationToken.None);
    }

    private async Task<OrcamentoDto> Obter(int id)
    {
        using var db = _banco.NovoContexto();
        return await new ObterOrcamentoHandler(new OrcamentoRepository(db)).Handle(new(id), CancellationToken.None);
    }

    [Fact]
    public async Task Cria_orcamento_do_simples_e_le_de_volta_igual()
    {
        var clienteId = ClienteNovo(RegimeTributario.SimplesNacional, AnexoSimples.III);

        var criado = await Criar(new(clienteId, "Pacote de exames", _itens, 500_000m, null, null));
        var lido = await Obter(criado.Id);

        Assert.Equal(4000m, lido.ValorTotal);
        Assert.Equal(["Consulta", "Exame"], lido.Itens.Select(i => i.Descricao));
        Assert.NotNull(lido.Simples);
        Assert.Equal(AnexoSimples.III, lido.Simples.Anexo);
        Assert.Equal(3, lido.Simples.Faixa);
        Assert.Equal(0.09972m, lido.Simples.AliquotaEfetiva);
        Assert.Equal(398.88m, lido.Simples.ImpostoEstimado);
        Assert.False(lido.Simples.InicioDeAtividade);
        Assert.Equal(criado.Simples, lido.Simples);
    }

    [Fact]
    public async Task Primeiro_mes_de_atividade_usa_o_orcamento_vezes_12()
    {
        var clienteId = ClienteNovo(RegimeTributario.SimplesNacional, AnexoSimples.III);

        var orcamento = await Criar(new(clienteId, "Primeiro serviço", _itens, null, new InicioDeAtividadeDto(0, 0m), null));

        Assert.Equal(48_000m, orcamento.Simples!.Rbt12);
        Assert.True(orcamento.Simples.InicioDeAtividade);
        Assert.Equal(0.06m, orcamento.Simples.AliquotaEfetiva);
        Assert.Equal(240m, orcamento.Simples.ImpostoEstimado);
    }

    [Fact]
    public async Task Depois_do_primeiro_mes_usa_a_media_dos_meses_anteriores()
    {
        var clienteId = ClienteNovo(RegimeTributario.SimplesNacional, AnexoSimples.III);

        // 3 meses com R$ 75.000: média de 25.000, RBT12 de 300.000, 2ª faixa
        var orcamento = await Criar(new(clienteId, "Serviço", _itens, null, new InicioDeAtividadeDto(3, 75_000m), null));

        Assert.Equal(300_000m, orcamento.Simples!.Rbt12);
        Assert.Equal(2, orcamento.Simples.Faixa);
        Assert.Equal(0.0808m, orcamento.Simples.AliquotaEfetiva);
    }

    [Fact]
    public async Task Rbt12_e_inicio_de_atividade_juntos_sao_recusados()
    {
        var clienteId = ClienteNovo(RegimeTributario.SimplesNacional, AnexoSimples.I);
        var erro = await Assert.ThrowsAsync<ValidacaoException>(() =>
            Criar(new(clienteId, "Venda", _itens, 100_000m, new InicioDeAtividadeDto(2, 10_000m), null)));
        Assert.Equal("rbt12", erro.Campo);
    }

    [Fact]
    public async Task Simples_sem_receita_e_recusado()
    {
        var clienteId = ClienteNovo(RegimeTributario.SimplesNacional, AnexoSimples.I);
        var erro = await Assert.ThrowsAsync<ValidacaoException>(() => Criar(new(clienteId, "Venda", _itens, null, null, null)));
        Assert.Equal("rbt12", erro.Campo);
    }

    [Fact]
    public async Task Fator_R_usa_a_folha_informada()
    {
        var clienteId = ClienteNovo(RegimeTributario.SimplesNacional, AnexoSimples.V, fatorR: true);

        var orcamento = await Criar(new(clienteId, "Sistema", _itens, 500_000m, null, 100_000m));

        Assert.Equal(0.2m, orcamento.Simples!.FatorR);
        Assert.Equal(AnexoSimples.V, orcamento.Simples.Anexo);
        Assert.Equal(100_000m, orcamento.Simples.Folha12Meses);
    }

    [Fact]
    public async Task Fator_R_sem_folha_aponta_o_campo()
    {
        var clienteId = ClienteNovo(RegimeTributario.SimplesNacional, AnexoSimples.V, fatorR: true);
        var erro = await Assert.ThrowsAsync<DomainException>(() => Criar(new(clienteId, "Sistema", _itens, 500_000m, null, null)));
        Assert.Equal("folha12Meses", erro.Campo);
    }

    [Theory]
    [InlineData(true, false, false, "rbt12")]
    [InlineData(false, true, false, "rbt12")]
    [InlineData(false, false, true, "folha12Meses")]
    public async Task Fora_do_simples_recusa_dados_de_receita(bool rbt12, bool inicio, bool folha, string campo)
    {
        var clienteId = ClienteNovo(RegimeTributario.LucroReal, null);
        var erro = await Assert.ThrowsAsync<ValidacaoException>(() => Criar(new(
            clienteId,
            "Obra",
            _itens,
            rbt12 ? 100m : null,
            inicio ? new InicioDeAtividadeDto(1, 1m) : null,
            folha ? 1m : null)));
        Assert.Equal(campo, erro.Campo);
    }

    [Fact]
    public async Task Fora_do_simples_sai_sem_imposto()
    {
        var clienteId = ClienteNovo(RegimeTributario.LucroPresumido, null);
        var orcamento = await Criar(new(clienteId, "Material", _itens, null, null, null));
        Assert.Null(orcamento.Simples);
        Assert.Equal(RegimeTributario.LucroPresumido, orcamento.Regime);
    }

    [Fact]
    public async Task Cliente_inexistente_aponta_o_campo()
    {
        var erro = await Assert.ThrowsAsync<ValidacaoException>(() => Criar(new(999, "Venda", _itens, 1m, null, null)));
        Assert.Equal("clienteId", erro.Campo);
    }

    [Fact]
    public async Task Lista_do_mais_novo_ao_mais_antigo_e_filtra_por_cliente()
    {
        var simples = ClienteNovo(RegimeTributario.SimplesNacional, AnexoSimples.III);
        var presumido = ClienteNovo(RegimeTributario.LucroPresumido, null);
        await Criar(new(simples, "Primeiro", _itens, 500_000m, null, null));
        await Criar(new(presumido, "Segundo", _itens, null, null, null));

        using var db = _banco.NovoContexto();
        var handler = new ListarOrcamentosHandler(new OrcamentoRepository(db));

        var todos = await handler.Handle(new(), CancellationToken.None);
        Assert.Equal(["Segundo", "Primeiro"], todos.Select(o => o.Titulo));
        Assert.Equal([null, 398.88m], todos.Select(o => o.ImpostoEstimado));

        var doCliente = await handler.Handle(new(presumido), CancellationToken.None);
        Assert.Equal("Segundo", Assert.Single(doCliente).Titulo);
    }

    [Fact]
    public async Task Gera_o_pdf_do_orcamento()
    {
        var clienteId = ClienteNovo(RegimeTributario.SimplesNacional, AnexoSimples.V, fatorR: true);
        var orcamento = await Criar(new(clienteId, "Sistema", _itens, 500_000m, null, 150_000m));

        using var db = _banco.NovoContexto();
        var pdf = await new GerarPdfOrcamentoHandler(new OrcamentoRepository(db), new GeradorPdfOrcamento())
            .Handle(new(orcamento.Id), CancellationToken.None);

        Assert.Equal($"orcamento-{orcamento.Id}.pdf", pdf.Nome);
        Assert.Equal("%PDF"u8.ToArray(), pdf.Conteudo[..4]);
    }

    [Fact]
    public async Task Pdf_de_orcamento_inexistente_da_nao_encontrado()
    {
        using var db = _banco.NovoContexto();
        await Assert.ThrowsAsync<NaoEncontradoException>(() =>
            new GerarPdfOrcamentoHandler(new OrcamentoRepository(db), new GeradorPdfOrcamento()).Handle(new(1), CancellationToken.None));
    }

    public void Dispose() => _banco.Dispose();
}
