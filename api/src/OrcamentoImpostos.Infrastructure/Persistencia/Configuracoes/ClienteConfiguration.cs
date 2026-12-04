using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrcamentoImpostos.Domain.Clientes;

namespace OrcamentoImpostos.Infrastructure.Persistencia.Configuracoes;

public sealed class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.ToTable("clientes");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("id");
        builder.Property(c => c.RazaoSocial).HasColumnName("razao_social").HasMaxLength(Cliente.TamanhoMaximoRazaoSocial).IsRequired();
        // gravado sem máscara; a conversão passa pela validação ao ler
        builder.Property(c => c.Cnpj)
            .HasColumnName("cnpj")
            .HasMaxLength(14)
            .HasConversion(cnpj => cnpj.Valor, valor => Cnpj.Criar(valor))
            .IsRequired();
        builder.HasIndex(c => c.Cnpj).IsUnique();
        builder.Property(c => c.Regime).HasColumnName("regime").HasConversion<string>().HasMaxLength(20);
        builder.Property(c => c.Anexo).HasColumnName("anexo").HasConversion<string>().HasMaxLength(3);
        builder.Property(c => c.SujeitoAoFatorR).HasColumnName("sujeito_fator_r");
        builder.Property(c => c.CriadoEm).HasColumnName("criado_em");
    }
}
