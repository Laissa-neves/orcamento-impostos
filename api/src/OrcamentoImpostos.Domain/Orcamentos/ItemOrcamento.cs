using OrcamentoImpostos.Domain.Comum;

namespace OrcamentoImpostos.Domain.Orcamentos;

public sealed class ItemOrcamento
{
    public const int QuantidadeMaxima = 100_000;
    public const decimal ValorUnitarioMaximo = 10_000_000m;

    public int Id { get; private set; }
    public int Ordem { get; private set; }
    public string Descricao { get; private set; } = "";
    public int Quantidade { get; private set; }
    public decimal ValorUnitario { get; private set; }
    public decimal ValorTotal { get; private set; }

    private ItemOrcamento() { }

    internal static ItemOrcamento Criar(int ordem, string descricao, int quantidade, decimal valorUnitario)
    {
        var campo = $"itens[{ordem - 1}]";
        var texto = (descricao ?? "").Trim();
        if (texto.Length == 0) throw new DomainException($"{campo}.descricao", "Descreva o item.");
        if (texto.Length > 200) throw new DomainException($"{campo}.descricao", "A descrição passa de 200 caracteres.");
        if (quantidade is < 1 or > QuantidadeMaxima)
            throw new DomainException($"{campo}.quantidade", "A quantidade vai de 1 a 100.000.");
        if (valorUnitario <= 0) throw new DomainException($"{campo}.valorUnitario", "O valor unitário precisa ser maior que zero.");
        if (valorUnitario > ValorUnitarioMaximo)
            throw new DomainException($"{campo}.valorUnitario", "O valor unitário passa de R$ 10.000.000,00.");
        if (!Dinheiro.TemAteDuasCasas(valorUnitario))
            throw new DomainException($"{campo}.valorUnitario", "O valor unitário aceita até 2 casas decimais.");

        return new ItemOrcamento
        {
            Ordem = ordem,
            Descricao = texto,
            Quantidade = quantidade,
            ValorUnitario = valorUnitario,
            ValorTotal = Dinheiro.Arredondar(quantidade * valorUnitario),
        };
    }
}
