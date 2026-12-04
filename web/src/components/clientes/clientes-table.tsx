"use client";

import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { Button, Notice, TableWrap, Tag, tdClass, thClass } from "@/components/ui";
import { api } from "@/lib/api";
import { REGIME_LABELS } from "@/lib/labels";

export function ClientesTable() {
  const queryClient = useQueryClient();
  const clientes = useQuery({ queryKey: ["clientes"], queryFn: api.clientes });
  const excluir = useMutation({
    mutationFn: api.excluirCliente,
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ["clientes"] }),
  });

  if (clientes.isPending) return <p className="text-sm text-slate-600">Carregando clientes...</p>;
  if (clientes.isError) return <Notice tone="error">{clientes.error.message}</Notice>;
  if (clientes.data.length === 0) return <Notice tone="info">Nenhum cliente cadastrado ainda.</Notice>;

  return (
    <div className="space-y-3">
      {excluir.isError && <Notice tone="error">{excluir.error.message}</Notice>}
      <TableWrap>
        <table className="w-full min-w-xl border-collapse">
          <caption className="sr-only">Clientes cadastrados</caption>
          <thead className="border-b border-slate-200 bg-slate-50">
            <tr>
              <th scope="col" className={thClass}>Cliente</th>
              <th scope="col" className={thClass}>Regime</th>
              <th scope="col" className={thClass}>
                <span className="sr-only">Ações</span>
              </th>
            </tr>
          </thead>
          <tbody className="divide-y divide-slate-100">
            {clientes.data.map((cliente) => (
              <tr key={cliente.id}>
                <td className={tdClass}>
                  <span className="font-medium">{cliente.razaoSocial}</span>
                  <span className="block font-mono text-xs text-slate-600">{cliente.cnpj}</span>
                </td>
                <td className={tdClass}>
                  <span className="flex flex-wrap gap-1.5">
                    <Tag tone={cliente.regime === "SimplesNacional" ? "accent" : "neutral"}>{REGIME_LABELS[cliente.regime]}</Tag>
                    {cliente.anexo && <Tag>Anexo {cliente.anexo}</Tag>}
                    {cliente.sujeitoAoFatorR && <Tag tone="warn">Fator R</Tag>}
                  </span>
                </td>
                <td className={`${tdClass} text-right`}>
                  <Button
                    variant="danger"
                    className="px-3 py-1 text-xs"
                    busy={excluir.isPending && excluir.variables === cliente.id}
                    onClick={() => {
                      if (window.confirm(`Excluir ${cliente.razaoSocial}?`)) excluir.mutate(cliente.id);
                    }}
                    aria-label={`Excluir ${cliente.razaoSocial}`}
                  >
                    Excluir
                  </Button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </TableWrap>
    </div>
  );
}
