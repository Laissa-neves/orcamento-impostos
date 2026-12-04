using OrcamentoImpostos.Application.Abstracoes;
using OrcamentoImpostos.Application.Orcamentos;
using OrcamentoImpostos.Domain.Clientes;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace OrcamentoImpostos.Infrastructure.Pdf;

public sealed class GeradorPdfOrcamento : IGeradorPdfOrcamento
{
    private const string Destaque = "#0f5c55";

    static GeradorPdfOrcamento() => QuestPDF.Settings.License = LicenseType.Community;

    public byte[] Gerar(OrcamentoDto orcamento) =>
        Document.Create(documento => documento.Page(pagina =>
        {
            pagina.Size(PageSizes.A4);
            pagina.Margin(36);
            pagina.DefaultTextStyle(estilo => estilo.FontSize(10));

            pagina.Header().Element(cabecalho => Cabecalho(cabecalho, orcamento));
            pagina.Content().PaddingVertical(16).Column(coluna =>
            {
                coluna.Spacing(16);
                coluna.Item().Element(c => Cliente(c, orcamento));
                coluna.Item().Element(c => Itens(c, orcamento));
                coluna.Item().Element(c => Tributacao(c, orcamento));
            });
            pagina.Footer().AlignCenter().Text(texto =>
            {
                texto.DefaultTextStyle(e => e.FontSize(8).FontColor(Colors.Grey.Darken1));
                texto.Span("Imposto estimado para referência. Não substitui a apuração mensal no PGDAS-D. Página ");
                texto.CurrentPageNumber();
                texto.Span(" de ");
                texto.TotalPages();
            });
        })).GeneratePdf();

    private static void Cabecalho(IContainer container, OrcamentoDto orcamento) =>
        container.BorderBottom(1).BorderColor(Destaque).PaddingBottom(8).Row(linha =>
        {
            linha.RelativeItem().Column(coluna =>
            {
                coluna.Item().Text($"Orçamento nº {orcamento.Id}").FontSize(18).Bold().FontColor(Destaque);
                coluna.Item().Text(orcamento.Titulo).FontSize(12);
            });
            linha.ConstantItem(120).AlignRight().Text($"Emitido em {Formato.Data(orcamento.CriadoEm)}");
        });

    private static void Cliente(IContainer container, OrcamentoDto orcamento) =>
        container.Column(coluna =>
        {
            coluna.Item().Text("Cliente").Bold();
            coluna.Item().Text(orcamento.Cliente.RazaoSocial);
            coluna.Item().Text($"CNPJ {orcamento.Cliente.Cnpj}");
            coluna.Item().Text($"Regime: {NomeDoRegime(orcamento.Regime)}");
        });

    private static void Itens(IContainer container, OrcamentoDto orcamento) =>
        container.Table(tabela =>
        {
            tabela.ColumnsDefinition(colunas =>
            {
                colunas.ConstantColumn(24);
                colunas.RelativeColumn();
                colunas.ConstantColumn(50);
                colunas.ConstantColumn(90);
                colunas.ConstantColumn(90);
            });

            tabela.Header(cabecalho =>
            {
                cabecalho.Cell().Element(Titulo).Text("#").Bold();
                cabecalho.Cell().Element(Titulo).Text("Descrição").Bold();
                cabecalho.Cell().Element(Titulo).AlignRight().Text("Qtd.").Bold();
                cabecalho.Cell().Element(Titulo).AlignRight().Text("Valor unitário").Bold();
                cabecalho.Cell().Element(Titulo).AlignRight().Text("Total").Bold();
            });

            var numero = 1;
            foreach (var item in orcamento.Itens)
            {
                tabela.Cell().Element(Celula).Text($"{numero++}");
                tabela.Cell().Element(Celula).Text(item.Descricao);
                tabela.Cell().Element(Celula).AlignRight().Text($"{item.Quantidade}");
                tabela.Cell().Element(Celula).AlignRight().Text(Formato.Moeda(item.ValorUnitario));
                tabela.Cell().Element(Celula).AlignRight().Text(Formato.Moeda(item.ValorTotal));
            }

            tabela.Cell().ColumnSpan(4).Padding(4).AlignRight().Text("Total").Bold();
            tabela.Cell().Padding(4).AlignRight().Text(Formato.Moeda(orcamento.ValorTotal)).Bold();
        });

    private static IContainer Titulo(IContainer container) => container.Background(Colors.Grey.Lighten3).Padding(4);

    private static IContainer Celula(IContainer container) =>
        container.BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4);

    private static void Tributacao(IContainer container, OrcamentoDto orcamento) =>
        container.Background(Colors.Grey.Lighten4).Padding(10).Column(coluna =>
        {
            coluna.Spacing(2);
            coluna.Item().Text("Imposto estimado").Bold();

            if (orcamento.Simples is not { } simples)
            {
                coluna.Item().Text($"{NomeDoRegime(orcamento.Regime)}: estimativa de imposto não calculada por este sistema.");
                return;
            }

            coluna.Item().Text($"Simples Nacional, Anexo {simples.Anexo}, {simples.Faixa}ª faixa");
            if (simples.FatorR is { } fatorR)
                coluna.Item().Text($"Fator R: {Formato.Percentual(fatorR)} (folha de {Formato.Moeda(simples.Folha12Meses!.Value)})");
            var origem = simples.InicioDeAtividade ? " (proporcional, início de atividade)" : "";
            coluna.Item().Text($"Receita bruta dos últimos 12 meses: {Formato.Moeda(simples.Rbt12)}{origem}");
            coluna.Item().Text(
                $"Alíquota nominal {Formato.Percentual(simples.AliquotaNominal)}, parcela a deduzir {Formato.Moeda(simples.ParcelaADeduzir)}");
            coluna.Item().Text($"Alíquota efetiva: {Formato.Percentual(simples.AliquotaEfetiva, 4)}").Bold();
            coluna.Item().Text($"DAS estimado sobre este orçamento: {Formato.Moeda(simples.ImpostoEstimado)}").Bold().FontColor(Destaque);
        });

    private static string NomeDoRegime(RegimeTributario regime) => regime switch
    {
        RegimeTributario.SimplesNacional => "Simples Nacional",
        RegimeTributario.LucroPresumido => "Lucro Presumido",
        RegimeTributario.LucroReal => "Lucro Real",
        _ => regime.ToString(),
    };
}
