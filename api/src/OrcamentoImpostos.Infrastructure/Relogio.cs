using OrcamentoImpostos.Application.Abstracoes;

namespace OrcamentoImpostos.Infrastructure;

public sealed class RelogioDoSistema : IRelogio
{
    public DateTime Agora => DateTime.UtcNow;
}
