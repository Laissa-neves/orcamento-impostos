using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrcamentoImpostos.Domain.Orcamentos;

namespace OrcamentoImpostos.Infrastructure.Persistencia.Configuracoes;

public sealed class OrcamentoConfiguration : IEntityTypeConfiguration<Orcamento>
{
    public void Configure(EntityTypeBuilder<Orcamento> builder)
    {
        builder.ToTable("orcamentos");
        builder.HasKey(o => o.Id);
        builder.Property(o => o.Id).HasColumnName("id");
        builder.Property(o => o.ClienteId).HasColumnName("cliente_id");
        builder.HasOne(o => o.Cliente).WithMany().HasForeignKey(o => o.ClienteId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(o => o.Titulo).HasColumnName("titulo").HasMaxLength(120).IsRequired();
        builder.Property(o => o.CriadoEm).HasColumnName("criado_em");
        builder.HasIndex(o => o.CriadoEm);
        builder.Property(o => o.ValorTotal).HasColumnName("valor_total").HasPrecision(14, 2);

        builder.Property(o => o.Regime).HasColumnName("regime").HasConversion<string>().HasMaxLength(20);
        builder.Property(o => o.Anexo).HasColumnName("anexo").HasConversion<string>().HasMaxLength(3);
        builder.Property(o => o.Rbt12).HasColumnName("rbt12").HasPrecision(14, 2);
        builder.Property(o => o.InicioDeAtividade).HasColumnName("inicio_de_atividade");
        builder.Property(o => o.Folha12Meses).HasColumnName("folha_12_meses").HasPrecision(14, 2);
        builder.Property(o => o.FatorR).HasColumnName("fator_r").HasPrecision(8, 4);
        builder.Property(o => o.Faixa).HasColumnName("faixa");
        builder.Property(o => o.AliquotaNominal).HasColumnName("aliquota_nominal").HasPrecision(7, 4);
        builder.Property(o => o.ParcelaADeduzir).HasColumnName("parcela_a_deduzir").HasPrecision(14, 2);
        builder.Property(o => o.AliquotaEfetiva).HasColumnName("aliquota_efetiva").HasPrecision(9, 6);
        builder.Property(o => o.ImpostoEstimado).HasColumnName("imposto_estimado").HasPrecision(14, 2);

        builder.OwnsMany(o => o.Itens, item =>
        {
            item.ToTable("orcamento_itens");
            item.WithOwner().HasForeignKey("orcamento_id");
            item.HasKey(i => i.Id);
            item.Property(i => i.Id).HasColumnName("id");
            item.Property(i => i.Ordem).HasColumnName("ordem");
            item.Property(i => i.Descricao).HasColumnName("descricao").HasMaxLength(200).IsRequired();
            item.Property(i => i.Quantidade).HasColumnName("quantidade");
            item.Property(i => i.ValorUnitario).HasColumnName("valor_unitario").HasPrecision(14, 2);
            item.Property(i => i.ValorTotal).HasColumnName("valor_total").HasPrecision(14, 2);
        });
        builder.Navigation(o => o.Itens).HasField("_itens").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
