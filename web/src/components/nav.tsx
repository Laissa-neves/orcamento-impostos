"use client";

import Link from "next/link";
import { usePathname } from "next/navigation";

const LINKS = [
  { href: "/", label: "Início" },
  { href: "/clientes", label: "Clientes" },
  { href: "/orcamentos", label: "Orçamentos" },
  { href: "/simulador", label: "Simulador" },
];

export function Nav() {
  return <NavLinks pathname={usePathname()} />;
}

// sem caminho (enquanto a rota dinâmica carrega), nenhum link aparece como atual
export function NavLinks({ pathname }: { pathname: string | null }) {
  return (
    <nav aria-label="Principal">
      <ul className="-mx-2 flex flex-wrap gap-1 text-sm sm:mx-0">
        {LINKS.map(({ href, label }) => {
          const current = pathname !== null && (href === "/" ? pathname === "/" : pathname.startsWith(href));
          return (
            <li key={href}>
              <Link
                href={href}
                aria-current={current ? "page" : undefined}
                className={`block rounded-md px-2.5 py-1.5 font-medium transition-colors sm:px-3 sm:py-2 ${
                  current ? "bg-accent-soft text-accent-strong" : "text-slate-600 hover:bg-slate-100 hover:text-ink"
                }`}
              >
                {label}
              </Link>
            </li>
          );
        })}
      </ul>
    </nav>
  );
}
