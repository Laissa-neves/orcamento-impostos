"use client";

import { useQuery } from "@tanstack/react-query";
import Link from "next/link";
import { Notice, TableWrap, tdClass, thClass } from "@/components/ui";
import { api } from "@/lib/api";
import { REGIME_LABELS, formatDate } from "@/lib/labels";
import { formatBrl } from "@/lib/money";

export function OrcamentosTable({ limit }: { limit?: number }) {
  const orcamentos = useQuery({ queryKey: ["orcamentos"], queryFn: api.orcamentos });

  if (orcamentos.isPending) return <p className="text-sm text-slate-600">Carregando orçamentos...</p>;
  if (orcamentos.isError) return <Notice tone="error">{orcamentos.error.message}</Notice>;
  if (orcamentos.data.length === 0) {
    return (
      <Notice tone="info">
        Nenhum orçamento ainda.{" "}
        <Link href="/orcamentos/novo" className="font-semibold text-accent underline">
          Criar o primeiro
        </Link>
        .
      </Notice>
    );
  }

  const linhas = limit ? orcamentos.data.slice(0, limit) : orcamentos.data;

  return (
    <TableWrap>
      <table className="w-full min-w-2xl border-collapse">
        <caption className="sr-only">Orçamentos</caption>
        <thead className="border-b border-slate-200 bg-slate-50">
          <tr>
            <th scope="col" className={thClass}>Nº</th>
            <th scope="col" className={thClass}>Orçamento</th>
            <th scope="col" className={`${thClass} text-right`}>Total</th>
            <th scope="col" className={`${thClass} text-right`}>Imposto estimado</th>
            <th scope="col" className={thClass}>Data</th>
          </tr>
        </thead>
        <tbody className="divide-y divide-slate-100">
          {linhas.map((orcamento) => (
            <tr key={orcamento.id}>
              <td className={`${tdClass} tabular-nums`}>{orcamento.id}</td>
              <td className={tdClass}>
                <Link href={`/orcamentos/${orcamento.id}`} className="font-medium text-accent hover:underline">
                  {orcamento.titulo}
                </Link>
                <span className="block text-xs text-slate-600">{orcamento.razaoSocial}</span>
              </td>
              <td className={`${tdClass} text-right tabular-nums`}>{formatBrl(orcamento.valorTotal)}</td>
              <td className={`${tdClass} text-right tabular-nums`}>
                {orcamento.impostoEstimado === null ? (
                  <span className="text-xs text-slate-500">{REGIME_LABELS[orcamento.regime]}, sem cálculo</span>
                ) : (
                  formatBrl(orcamento.impostoEstimado)
                )}
              </td>
              <td className={`${tdClass} tabular-nums`}>{formatDate(orcamento.criadoEm)}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </TableWrap>
  );
}
