using OrcamentoImpostos.Domain.Clientes;

namespace OrcamentoImpostos.Application.Clientes;

public sealed record ClienteDto(
    int Id,
    string RazaoSocial,
    string Cnpj,
    RegimeTributario Regime,
    AnexoSimples? Anexo,
    bool SujeitoAoFatorR,
    DateTime CriadoEm)
{
    public static ClienteDto De(Cliente cliente) => new(
        cliente.Id,
        cliente.RazaoSocial,
        cliente.Cnpj.Formatado,
        cliente.Regime,
        cliente.Anexo,
        cliente.SujeitoAoFatorR,
        cliente.CriadoEm);
}
