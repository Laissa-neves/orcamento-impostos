import type { Metadata } from "next";
import { Simulador } from "@/components/simulador/simulador";
import { PageHeader } from "@/components/ui";

export const metadata: Metadata = { title: "Simulador" };

export default function Page() {
  return (
    <>
      <PageHeader title="E se eu faturar mais?">
        Some um valor ao RBT12 de hoje e veja se a empresa muda de faixa, quanto sobe a alíquota efetiva e se passa do
        limite do Simples.
      </PageHeader>
      <Simulador />
    </>
  );
}
