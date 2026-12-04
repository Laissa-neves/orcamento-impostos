using OrcamentoImpostos.Application.Orcamentos;

namespace OrcamentoImpostos.Application.Abstracoes;

public interface IRelogio
{
    DateTime Agora { get; }
}

public interface IGeradorPdfOrcamento
{
    byte[] Gerar(OrcamentoDto orcamento);
}
