using OrcamentoImpostos.Domain.Comum;

namespace OrcamentoImpostos.Domain.Clientes;

public sealed class Cliente
{
    public const int TamanhoMaximoRazaoSocial = 150;

    public int Id { get; private set; }
    public string RazaoSocial { get; private set; } = "";
    public Cnpj Cnpj { get; private set; } = null!;
    public RegimeTributario Regime { get; private set; }

    /// <summary>Só existe no Simples Nacional.</summary>
    public AnexoSimples? Anexo { get; private set; }

    /// <summary>
    /// Atividade que alterna entre os Anexos III e V conforme o Fator R. Só vale para cliente do Simples
    /// cadastrado no Anexo III ou V.
    /// </summary>
    public bool SujeitoAoFatorR { get; private set; }

    public DateTime CriadoEm { get; private set; }

    private Cliente() { }

    public static Cliente Criar(
        string razaoSocial,
        string cnpj,
        RegimeTributario regime,
        AnexoSimples? anexo,
        bool sujeitoAoFatorR,
        DateTime criadoEm)
    {
        var nome = (razaoSocial ?? "").Trim();
        if (nome.Length < 3) throw new DomainException("razaoSocial", "Informe a razão social com pelo menos 3 letras.");
        if (nome.Length > TamanhoMaximoRazaoSocial)
            throw new DomainException("razaoSocial", $"A razão social passa de {TamanhoMaximoRazaoSocial} caracteres.");

        if (!Enum.IsDefined(regime)) throw new DomainException("regime", "Regime tributário inválido.");

        if (regime == RegimeTributario.SimplesNacional)
        {
            if (anexo is null) throw new DomainException("anexo", "Escolha o anexo do Simples Nacional.");
            if (!Enum.IsDefined(anexo.Value)) throw new DomainException("anexo", "Anexo inválido.");
            if (sujeitoAoFatorR && anexo is not (AnexoSimples.III or AnexoSimples.V))
                throw new DomainException("sujeitoAoFatorR", "O Fator R só vale para atividades dos Anexos III e V.");
        }
        else
        {
            if (anexo is not null) throw new DomainException("anexo", "Anexo só existe para o Simples Nacional.");
            if (sujeitoAoFatorR) throw new DomainException("sujeitoAoFatorR", "O Fator R só existe no Simples Nacional.");
        }

        return new Cliente
        {
            RazaoSocial = nome,
            Cnpj = Cnpj.Criar(cnpj),
            Regime = regime,
            Anexo = anexo,
            SujeitoAoFatorR = sujeitoAoFatorR,
            CriadoEm = criadoEm,
        };
    }
}
