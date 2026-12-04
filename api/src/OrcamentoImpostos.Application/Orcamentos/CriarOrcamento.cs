using OrcamentoImpostos.Application.Abstracoes;
using OrcamentoImpostos.Domain.Clientes;
using OrcamentoImpostos.Domain.Orcamentos;
using OrcamentoImpostos.Domain.Simples;

namespace OrcamentoImpostos.Application.Orcamentos;

/// <param name="Rbt12">Para cliente do Simples com 12 meses ou mais de atividade.</param>
/// <param name="InicioDeAtividade">Para cliente do Simples com menos de 12 meses. Exclui <paramref name="Rbt12"/>.</param>
/// <param name="Folha12Meses">Só para cliente sujeito ao Fator R.</param>
public sealed record CriarOrcamentoCommand(
    int ClienteId,
    string Titulo,
    IReadOnlyList<NovoItem> Itens,
    decimal? Rbt12,
    InicioDeAtividadeDto? InicioDeAtividade,
    decimal? Folha12Meses) : ICommand<OrcamentoDto>;

/// <param name="MesesAnteriores">Meses completos antes do mês do orçamento, de 0 a 11.</param>
/// <param name="ReceitaAcumulada">Receita desses meses.</param>
public sealed record InicioDeAtividadeDto(int MesesAnteriores, decimal ReceitaAcumulada);

public sealed class CriarOrcamentoHandler(
    IClienteRepository clientes,
    IOrcamentoRepository orcamentos,
    IRelogio relogio) : ICommandHandler<CriarOrcamentoCommand, OrcamentoDto>
{
    public async Task<OrcamentoDto> Handle(CriarOrcamentoCommand command, CancellationToken cancellationToken)
    {
        var cliente = await clientes.ObterAsync(command.ClienteId, cancellationToken)
            ?? throw new ValidacaoException("clienteId", "Cliente não encontrado.");

        var receita = cliente.Regime == RegimeTributario.SimplesNacional
            ? ReceitaDoSimples(command)
            : SemReceita(command);

        var orcamento = Orcamento.Criar(cliente, command.Titulo, command.Itens ?? [], receita, relogio.Agora);
        await orcamentos.AdicionarAsync(orcamento, cancellationToken);
        return OrcamentoDto.De(orcamento);
    }

    private static ReceitaDoCliente ReceitaDoSimples(CriarOrcamentoCommand command)
    {
        if (command.InicioDeAtividade is { } inicio)
        {
            if (command.Rbt12 is not null)
                throw new ValidacaoException("rbt12", "Informe o RBT12 ou o início de atividade, não os dois.");

            // no primeiro mês, a receita do mês é o próprio orçamento
            var receitaDoMes = Orcamento.SomarItens(command.Itens ?? []);
            var rbt12 = ReceitaBruta12Meses.InicioDeAtividade(inicio.MesesAnteriores, inicio.ReceitaAcumulada, receitaDoMes);
            return new ReceitaDoCliente(rbt12, command.Folha12Meses, InicioDeAtividade: true);
        }

        if (command.Rbt12 is null)
            throw new ValidacaoException("rbt12", "Informe a receita bruta dos últimos 12 meses.");

        return new ReceitaDoCliente(command.Rbt12.Value, command.Folha12Meses, InicioDeAtividade: false);
    }

    private static ReceitaDoCliente? SemReceita(CriarOrcamentoCommand command)
    {
        if (command.Rbt12 is not null || command.InicioDeAtividade is not null)
            throw new ValidacaoException("rbt12", "Receita bruta só é usada para cliente do Simples Nacional.");
        if (command.Folha12Meses is not null)
            throw new ValidacaoException("folha12Meses", "A folha de salários só é usada no Simples Nacional.");
        return null;
    }
}
