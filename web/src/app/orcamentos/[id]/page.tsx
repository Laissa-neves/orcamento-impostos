import type { Metadata } from "next";
import { Suspense } from "react";
import { OrcamentoDetalhe } from "@/components/orcamentos/orcamento-detalhe";

export const metadata: Metadata = { title: "Orçamento" };

export default function Page({ params }: PageProps<"/orcamentos/[id]">) {
  return (
    <Suspense fallback={<p className="text-sm text-slate-600">Carregando orçamento...</p>}>
      <Conteudo params={params} />
    </Suspense>
  );
}

async function Conteudo({ params }: { params: PageProps<"/orcamentos/[id]">["params"] }) {
  const { id } = await params;
  return <OrcamentoDetalhe id={Number(id)} />;
}
