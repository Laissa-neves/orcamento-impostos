"use client";

import { useQuery } from "@tanstack/react-query";
import { Card, Notice, TableWrap, Tag, tdClass, thClass } from "@/components/ui";
import { api, pdfUrl } from "@/lib/api";
import { ANEXO_LABELS, REGIME_LABELS, formatDate } from "@/lib/labels";
import { formatBrl, formatPercent } from "@/lib/money";
import type { Orcamento, TributacaoSimples } from "@/lib/types";

export function OrcamentoDetalhe({ id }: { id: number }) {
  const orcamento = useQuery({ queryKey: ["orcamentos", id], queryFn: () => api.orcamento(id), enabled: Number.isInteger(id) });

  if (!Number.isInteger(id)) return <Notice tone="error">Número de orçamento inválido.</Notice>;
  if (orcamento.isPending) return <p className="text-sm text-slate-600">Carregando orçamento...</p>;
  if (orcamento.isError) return <Notice tone="error">{orcamento.error.message}</Notice>;

  const dados = orcamento.data;
  return (
    <div className="space-y-6">
      <div className="flex flex-col gap-3 sm:flex-row sm:items-start sm:justify-between">
        <div>
          <p className="text-sm text-slate-600">
            Orçamento nº {dados.id}, de {formatDate(dados.criadoEm)}
          </p>
          <h1 className="text-2xl font-semibold tracking-tight sm:text-3xl">{dados.titulo}</h1>
          <p className="mt-1 text-slate-700">
            {dados.cliente.razaoSocial} <span className="font-mono text-sm text-slate-500">{dados.cliente.cnpj}</span>
          </p>
        </div>
        <a
          href={pdfUrl(dados.id)}
          className="inline-flex items-center justify-center rounded-md bg-accent px-4 py-2 text-sm font-semibold text-white hover:bg-accent-strong"
        >
          Baixar PDF
        </a>
      </div>

      <Itens orcamento={dados} />
      {dados.simples ? (
        <Tributacao simples={dados.simples} total={dados.valorTotal} />
      ) : (
        <Notice tone="info">{REGIME_LABELS[dados.regime]}: estimativa de imposto não calculada.</Notice>
      )}
    </div>
  );
}

function Itens({ orcamento }: { orcamento: Orcamento }) {
  return (
    <TableWrap>
      <table className="w-full min-w-xl border-collapse">
        <caption className="sr-only">Itens do orçamento</caption>
        <thead className="border-b border-slate-200 bg-slate-50">
          <tr>
            <th scope="col" className={thClass}>Descrição</th>
            <th scope="col" className={`${thClass} text-right`}>Qtd.</th>
            <th scope="col" className={`${thClass} text-right`}>Valor unitário</th>
            <th scope="col" className={`${thClass} text-right`}>Total</th>
          </tr>
        </thead>
        <tbody className="divide-y divide-slate-100">
          {orcamento.itens.map((item, index) => (
            <tr key={index}>
              <td className={tdClass}>{item.descricao}</td>
              <td className={`${tdClass} text-right tabular-nums`}>{item.quantidade}</td>
              <td className={`${tdClass} text-right tabular-nums`}>{formatBrl(item.valorUnitario)}</td>
              <td className={`${tdClass} text-right tabular-nums`}>{formatBrl(item.valorTotal)}</td>
            </tr>
          ))}
        </tbody>
        <tfoot className="border-t border-slate-200">
          <tr>
            <th scope="row" colSpan={3} className={`${tdClass} text-right font-semibold`}>
              Total
            </th>
            <td className={`${tdClass} text-right font-semibold tabular-nums`}>{formatBrl(orcamento.valorTotal)}</td>
          </tr>
        </tfoot>
      </table>
    </TableWrap>
  );
}

function Tributacao({ simples, total }: { simples: TributacaoSimples; total: number }) {
  return (
    <Card>
      <div className="flex flex-wrap items-center gap-2">
        <h2 className="text-lg font-semibold">Simples Nacional</h2>
        <Tag tone="accent">{ANEXO_LABELS[simples.anexo]}</Tag>
        <Tag>{simples.faixa}ª faixa</Tag>
        {simples.inicioDeAtividade && <Tag tone="warn">RBT12 proporcional</Tag>}
      </div>

      <dl className="mt-4 grid gap-x-6 gap-y-3 text-sm sm:grid-cols-2">
        {simples.fatorR !== null && simples.folha12Meses !== null && (
          <Item termo="Fator R">
            {formatPercent(simples.fatorR)} ({formatBrl(simples.folha12Meses)} de folha).{" "}
            {simples.fatorR >= 0.28 ? "28% ou mais: Anexo III." : "Abaixo de 28%: Anexo V."}
          </Item>
        )}
        <Item termo="Receita bruta dos últimos 12 meses">{formatBrl(simples.rbt12)}</Item>
        <Item termo="Alíquota nominal da faixa">{formatPercent(simples.aliquotaNominal)}</Item>
        <Item termo="Parcela a deduzir">{formatBrl(simples.parcelaADeduzir)}</Item>
      </dl>

      <div className="mt-5 rounded-md bg-slate-50 p-4 text-sm">
        <p className="font-medium">Alíquota efetiva = (RBT12 x alíquota nominal - parcela a deduzir) / RBT12</p>
        <p className="mt-1 font-mono text-slate-700">
          ({formatBrl(simples.rbt12)} x {formatPercent(simples.aliquotaNominal)} - {formatBrl(simples.parcelaADeduzir)}) /{" "}
          {formatBrl(simples.rbt12)} = <strong>{formatPercent(simples.aliquotaEfetiva, 4)}</strong>
        </p>
        <p className="mt-3 text-base">
          DAS estimado: {formatBrl(total)} x {formatPercent(simples.aliquotaEfetiva, 4)} ={" "}
          <strong className="text-accent-strong">{formatBrl(simples.impostoEstimado)}</strong>
        </p>
      </div>
    </Card>
  );
}

function Item({ termo, children }: { termo: string; children: React.ReactNode }) {
  return (
    <div>
      <dt className="text-slate-600">{termo}</dt>
      <dd className="font-medium tabular-nums">{children}</dd>
    </div>
  );
}
