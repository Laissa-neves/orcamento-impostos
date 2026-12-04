namespace OrcamentoImpostos.Application.Abstracoes;

/// <summary>Muda estado: cria, altera ou exclui.</summary>
public interface ICommand<TResultado>;

/// <summary>Só lê. Nunca grava nada.</summary>
public interface IQuery<TResultado>;

public interface ICommandHandler<in TCommand, TResultado> where TCommand : ICommand<TResultado>
{
    Task<TResultado> Handle(TCommand command, CancellationToken cancellationToken);
}

public interface IQueryHandler<in TQuery, TResultado> where TQuery : IQuery<TResultado>
{
    Task<TResultado> Handle(TQuery query, CancellationToken cancellationToken);
}
