using OrcamentoImpostos.Domain.Clientes;
using OrcamentoImpostos.Domain.Comum;

namespace OrcamentoImpostos.Tests.Domain;

public class CnpjTests
{
    [Theory]
    [InlineData("70.513.218/0001-25")]
    [InlineData("70513218000125")]
    [InlineData("83.528.505/0001-50")]
    [InlineData("19.526.907/0001-17")]
    [InlineData("20.107.337/0001-00")]
    [InlineData(" 49.720.352/0001-00 ")]
    public void Aceita_cnpj_numerico_com_e_sem_mascara(string entrada) => Assert.True(Cnpj.EhValido(entrada));

    [Theory]
    [InlineData("QM.7R2.K5T/0001-16")]
    [InlineData("QM7R2K5T000116")]
    [InlineData("qm.7r2.k5t/0001-16")]
    [InlineData("8Z.4NW.61P/0001-06")]
    public void Aceita_cnpj_alfanumerico(string entrada) => Assert.True(Cnpj.EhValido(entrada));

    [Theory]
    [InlineData("70.513.218/0001-26", "segundo dígito errado")]
    [InlineData("70.513.218/0001-35", "primeiro dígito errado")]
    [InlineData("QM.7R2.K5T/0001-61", "dígitos trocados")]
    [InlineData("QM.7R2.K5T/0001-1A", "letra no dígito verificador")]
    [InlineData("7051321800012", "13 caracteres")]
    [InlineData("705132180001255", "15 caracteres")]
    [InlineData("00000000000000", "zeros")]
    [InlineData("11.111.111/1111-11", "todos iguais")]
    [InlineData("70.513.218_0001-25", "separador estranho")]
    [InlineData("", "vazio")]
    [InlineData(null, "nulo")]
    public void Recusa_cnpj_invalido(string? entrada, string motivo) =>
        Assert.False(Cnpj.EhValido(entrada), motivo);

    [Fact]
    public void Formata_com_mascara_e_guarda_sem()
    {
        var cnpj = Cnpj.Criar("70513218000125");
        Assert.Equal("70513218000125", cnpj.Valor);
        Assert.Equal("70.513.218/0001-25", cnpj.Formatado);
        Assert.Equal("QM.7R2.K5T/0001-16", Cnpj.Criar("qm7r2k5t000116").Formatado);
    }

    [Fact]
    public void Mesmo_cnpj_com_e_sem_mascara_sao_iguais() =>
        Assert.Equal(Cnpj.Criar("70.513.218/0001-25"), Cnpj.Criar("70513218000125"));

    [Fact]
    public void Criar_com_cnpj_invalido_aponta_o_campo()
    {
        var erro = Assert.Throws<DomainException>(() => Cnpj.Criar("12.345.678/0001-00"));
        Assert.Equal("cnpj", erro.Campo);
    }
}
