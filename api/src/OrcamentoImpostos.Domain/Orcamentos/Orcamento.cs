using OrcamentoImpostos.Domain.Clientes;
using OrcamentoImpostos.Domain.Comum;
using OrcamentoImpostos.Domain.Simples;

namespace OrcamentoImpostos.Domain.Orcamentos;

public sealed class Orcamento
{
    public const int MaximoDeItens = 50;

    private readonly List<ItemOrcamento> _itens = [];

    public int Id { get; private set; }
    public int ClienteId { get; private set; }
    public Cliente Cliente { get; private set; } = null!;
    public string Titulo { get; private set; } = "";
    public DateTime CriadoEm { get; private set; }
    public IReadOnlyList<ItemOrcamento> Itens => _itens;
    public decimal ValorTotal { get; private set; }

    // retrato da tributação no momento do orçamento; mudar o cliente depois não altera o que foi orçado
    public RegimeTributario Regime { get; private set; }
    public AnexoSimples? Anexo { get; private set; }
    public decimal? Rbt12 { get; private set; }
    public bool InicioDeAtividade { get; private set; }
    public decimal? Folha12Meses { get; private set; }
    public decimal? FatorR { get; private set; }
    public int? Faixa { get; private set; }
    public decimal? AliquotaNominal { get; private set; }
    public decimal? ParcelaADeduzir { get; private set; }
    public decimal? AliquotaEfetiva { get; private set; }
    public decimal? ImpostoEstimado { get; private set; }

    private Orcamento() { }

    public static Orcamento Criar(
        Cliente cliente,
        string titulo,
        IReadOnlyList<NovoItem> itens,
        ReceitaDoCliente? receita,
        DateTime criadoEm)
    {
        ArgumentNullException.ThrowIfNull(cliente);

        var nome = (titulo ?? "").Trim();
        if (nome.Length < 3) throw new DomainException("titulo", "Dê um título com pelo menos 3 letras.");
        if (nome.Length > 120) throw new DomainException("titulo", "O título passa de 120 caracteres.");
        if (itens is null || itens.Count == 0) throw new DomainException("itens", "Inclua pelo menos um item.");
        if (itens.Count > MaximoDeItens) throw new DomainException("itens", $"O orçamento aceita até {MaximoDeItens} itens.");

        var orcamento = new Orcamento
        {
            ClienteId = cliente.Id,
            Cliente = cliente,
            Titulo = nome,
            CriadoEm = criadoEm,
            Regime = cliente.Regime,
        };

        for (var i = 0; i < itens.Count; i++)
        {
            var item = itens[i];
            orcamento._itens.Add(ItemOrcamento.Criar(i + 1, item.Descricao, item.Quantidade, item.ValorUnitario));
        }
        orcamento.ValorTotal = orcamento._itens.Sum(i => i.ValorTotal);

        if (cliente.Regime == RegimeTributario.SimplesNacional)
            orcamento.CalcularSimples(cliente, receita ?? throw new DomainException("rbt12", "Informe a receita bruta dos últimos 12 meses."));
        else if (receita is not null)
            throw new DomainException("rbt12", "Receita bruta só é usada para cliente do Simples Nacional.");

        return orcamento;
    }

    /// <summary>Total dos itens, com cada item arredondado em centavos antes da soma.</summary>
    public static decimal SomarItens(IEnumerable<NovoItem> itens) =>
        itens.Sum(i => Dinheiro.Arredondar(i.Quantidade * i.ValorUnitario));

    private void CalcularSimples(Cliente cliente, ReceitaDoCliente receita)
    {
        var anexo = cliente.Anexo!.Value;

        if (cliente.SujeitoAoFatorR)
        {
            if (receita.Folha12Meses is null)
                throw new DomainException("folha12Meses", "Informe a folha de salários dos últimos 12 meses para calcular o Fator R.");
            FatorR = Simples.FatorR.Calcular(receita.Folha12Meses.Value, receita.Rbt12);
            anexo = Simples.FatorR.Anexo(FatorR.Value);
            Folha12Meses = receita.Folha12Meses;
        }
        else if (receita.Folha12Meses is not null)
        {
            throw new DomainException("folha12Meses", "A folha de salários só é usada quando há Fator R.");
        }

        var aliquota = CalculadoraSimples.Calcular(anexo, receita.Rbt12);

        Anexo = anexo;
        Rbt12 = receita.Rbt12;
        InicioDeAtividade = receita.InicioDeAtividade;
        Faixa = aliquota.Faixa.Numero;
        AliquotaNominal = aliquota.Faixa.AliquotaNominal;
        ParcelaADeduzir = aliquota.Faixa.ParcelaADeduzir;
        AliquotaEfetiva = aliquota.AliquotaEfetiva;
        ImpostoEstimado = aliquota.ImpostoSobre(ValorTotal);
    }
}
