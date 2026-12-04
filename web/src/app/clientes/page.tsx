import type { Metadata } from "next";
import { ClientesTable } from "@/components/clientes/clientes-table";
import { NovoClienteForm } from "@/components/clientes/novo-cliente-form";
import { PageHeader } from "@/components/ui";

export const metadata: Metadata = { title: "Clientes" };

export default function Page() {
  return (
    <>
      <PageHeader title="Clientes">
        O regime tributário e o anexo do Simples decidem como o imposto de cada orçamento é calculado. Cliente com
        orçamento não pode ser excluído.
      </PageHeader>
      <div className="grid gap-6 lg:grid-cols-[minmax(0,2fr)_minmax(0,3fr)]">
        <NovoClienteForm />
        <ClientesTable />
      </div>
    </>
  );
}
