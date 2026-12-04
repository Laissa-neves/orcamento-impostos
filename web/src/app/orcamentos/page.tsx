import type { Metadata } from "next";
import Link from "next/link";
import { OrcamentosTable } from "@/components/orcamentos/orcamentos-table";
import { PageHeader } from "@/components/ui";

export const metadata: Metadata = { title: "Orçamentos" };

export default function Page() {
  return (
    <>
      <div className="flex flex-col gap-4 sm:flex-row sm:items-start sm:justify-between">
        <PageHeader title="Orçamentos">
          Cada orçamento guarda o retrato da tributação no dia em que foi feito: anexo, faixa, alíquota e imposto.
        </PageHeader>
        <Link
          href="/orcamentos/novo"
          className="inline-flex shrink-0 items-center justify-center rounded-md bg-accent px-4 py-2 text-sm font-semibold text-white hover:bg-accent-strong"
        >
          Novo orçamento
        </Link>
      </div>
      <OrcamentosTable />
    </>
  );
}
