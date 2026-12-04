using OrcamentoImpostos.Application.Abstracoes;
using OrcamentoImpostos.Application.Clientes;
using OrcamentoImpostos.Application.Orcamentos;
using OrcamentoImpostos.Domain.Clientes;
using OrcamentoImpostos.Domain.Comum;
using OrcamentoImpostos.Domain.Orcamentos;
using OrcamentoImpostos.Infrastructure.Persistencia;

namespace OrcamentoImpostos.Tests.Application;

public sealed class ClienteHandlersTests : IDisposable
{
    private readonly BancoEmMemoria _banco = new();
    private readonly RelogioFixo _relogio = new();

    private async Task<ClienteDto> Criar(CriarClienteCommand command)
    {
        using var db = _banco.NovoContexto();
        return await new CriarClienteHandler(new ClienteRepository(db), _relogio).Handle(command, CancellationToken.None);
    }

    private static CriarClienteCommand Padaria(string cnpj = "70.513.218/0001-25") =>
        new("Padaria Trigo Dourado Ltda", cnpj, RegimeTributario.SimplesNacional, AnexoSimples.I, false);

    [Fact]
    public async Task Cria_e_devolve_o_cnpj_formatado()
    {
        var cliente = await Criar(Padaria("70513218000125"));

        Assert.True(cliente.Id > 0);
        Assert.Equal("70.513.218/0001-25", cliente.Cnpj);
        Assert.Equal(_relogio.Agora, cliente.CriadoEm);

        using var db = _banco.NovoContexto();
        var lido = await new ObterClienteHandler(new ClienteRepository(db)).Handle(new(cliente.Id), CancellationToken.None);
        Assert.Equal(cliente with { CriadoEm = lido.CriadoEm }, lido);
    }

    [Fact]
    public async Task Recusa_cnpj_repetido_mesmo_com_outra_mascara()
    {
        await Criar(Padaria("70.513.218/0001-25"));
        var erro = await Assert.ThrowsAsync<ValidacaoException>(() => Criar(Padaria("70513218000125")));
        Assert.Equal("cnpj", erro.Campo);
    }

    [Fact]
    public async Task Regra_do_dominio_chega_com_o_campo()
    {
        var erro = await Assert.ThrowsAsync<DomainException>(() =>
            Criar(new("Vale Azul Ltda", "27.093.104/0001-44", RegimeTributario.LucroPresumido, AnexoSimples.I, false)));
        Assert.Equal("anexo", erro.Campo);
    }

    [Fact]
    public async Task Lista_em_ordem_de_razao_social()
    {
        await Criar(new("Vale Azul Distribuidora Ltda", "27.093.104/0001-44", RegimeTributario.LucroPresumido, null, false));
        await Criar(Padaria());

        using var db = _banco.NovoContexto();
        var lista = await new ListarClientesHandler(new ClienteRepository(db)).Handle(new(), CancellationToken.None);
        Assert.Equal(["Padaria Trigo Dourado Ltda", "Vale Azul Distribuidora Ltda"], lista.Select(c => c.RazaoSocial));
    }

    [Fact]
    public async Task Obter_inexistente_da_nao_encontrado()
    {
        using var db = _banco.NovoContexto();
        await Assert.ThrowsAsync<NaoEncontradoException>(() =>
            new ObterClienteHandler(new ClienteRepository(db)).Handle(new(999), CancellationToken.None));
    }

    [Fact]
    public async Task Exclui_cliente_sem_orcamento()
    {
        var cliente = await Criar(Padaria());

        using (var db = _banco.NovoContexto())
            Assert.True(await new ExcluirClienteHandler(new ClienteRepository(db)).Handle(new(cliente.Id), CancellationToken.None));

        using var depois = _banco.NovoContexto();
        Assert.Empty(depois.Clientes);
    }

    [Fact]
    public async Task Nao_exclui_cliente_com_orcamento()
    {
        var cliente = await Criar(Padaria());
        using (var db = _banco.NovoContexto())
        {
            await new CriarOrcamentoHandler(new ClienteRepository(db), new OrcamentoRepository(db), _relogio).Handle(
                new(cliente.Id, "Encomenda", [new NovoItem("Pão", 10, 1m)], 100_000m, null, null),
                CancellationToken.None);
        }

        using var outro = _banco.NovoContexto();
        await Assert.ThrowsAsync<ConflitoException>(() =>
            new ExcluirClienteHandler(new ClienteRepository(outro)).Handle(new(cliente.Id), CancellationToken.None));
    }

    [Fact]
    public async Task Excluir_inexistente_da_nao_encontrado()
    {
        using var db = _banco.NovoContexto();
        await Assert.ThrowsAsync<NaoEncontradoException>(() =>
            new ExcluirClienteHandler(new ClienteRepository(db)).Handle(new(42), CancellationToken.None));
    }

    public void Dispose() => _banco.Dispose();
}
