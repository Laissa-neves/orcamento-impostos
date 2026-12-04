import type { Metadata } from "next";
import { Suspense } from "react";
import { NovoOrcamentoForm } from "@/components/orcamentos/novo-orcamento-form";
import { PageHeader } from "@/components/ui";

export const metadata: Metadata = { title: "Novo orçamento" };

export default function Page() {
  return (
    <>
      <PageHeader title="Novo orçamento">
        Os campos de receita mudam conforme o cliente: só o Simples Nacional pede RBT12, e só quem tem Fator R pede a
        folha de salários.
      </PageHeader>
      {/* o useFieldArray gera ids aleatórios para as linhas, então o formulário só existe no navegador */}
      <Suspense fallback={<p className="text-sm text-slate-600">Carregando formulário...</p>}>
        <NovoOrcamentoForm />
      </Suspense>
    </>
  );
}
