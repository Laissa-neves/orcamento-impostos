import Link from "next/link";
import { OrcamentosTable } from "@/components/orcamentos/orcamentos-table";

const AREAS = [
  {
    href: "/clientes",
    title: "Clientes",
    text: "Cadastro com CNPJ validado, regime tributário e anexo do Simples Nacional.",
  },
  {
    href: "/orcamentos/novo",
    title: "Novo orçamento",
    text: "Itens com valor em reais e o DAS estimado pela faixa de receita do cliente.",
  },
  {
    href: "/simulador",
    title: "Simulador",
    text: "Mostra a faixa e a alíquota efetiva se a empresa faturar um valor a mais.",
  },
];

export default function Home() {
  return (
    <>
      <div className="max-w-2xl">
        <h1 className="text-3xl font-semibold tracking-tight sm:text-4xl">Orçamento com impostos</h1>
        <p className="mt-3 text-lg text-slate-600">
          Monte o orçamento e veja quanto dele vai para o Simples Nacional, com a conta da alíquota efetiva aberta e o
          PDF pronto para enviar.
        </p>
      </div>

      <ul className="mt-8 grid gap-4 sm:grid-cols-3">
        {AREAS.map((area) => (
          <li key={area.href}>
            <Link
              href={area.href}
              className="block h-full rounded-lg border border-slate-200 bg-white p-5 transition-colors hover:border-accent"
            >
              <h2 className="font-semibold text-accent-strong">{area.title}</h2>
              <p className="mt-1.5 text-sm text-slate-600">{area.text}</p>
            </Link>
          </li>
        ))}
      </ul>

      <section className="mt-10">
        <h2 className="mb-3 text-lg font-semibold">Últimos orçamentos</h2>
        <OrcamentosTable limit={5} />
      </section>
    </>
  );
}
