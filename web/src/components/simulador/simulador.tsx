"use client";

import { zodResolver } from "@hookform/resolvers/zod";
import { useQuery } from "@tanstack/react-query";
import { useState } from "react";
import { useForm } from "react-hook-form";
import { Button, Card, Field, MoneyInput, Notice, TableWrap, Tag, describedBy, inputClass, tdClass, thClass } from "@/components/ui";
import { api } from "@/lib/api";
import { ANEXO_LABELS } from "@/lib/labels";
import { masked } from "@/lib/masked-register";
import { formatBrl, formatPercent, formatPontos, maskBrl } from "@/lib/money";
import { ANEXOS, type Cenario, type Simulacao } from "@/lib/types";
import { type SimuladorForm, simuladorSchema, toSimulacaoParams } from "@/schemas/simulador";

type Params = ReturnType<typeof toSimulacaoParams>;

export function Simulador() {
  const [params, setParams] = useState<Params | null>(null);
  const simulacao = useQuery({
    queryKey: ["simulacao", params],
    queryFn: () => api.simular(params!),
    enabled: params !== null,
  });

  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<SimuladorForm>({
    resolver: zodResolver(simuladorSchema),
    defaultValues: { anexo: "III", rbt12Atual: "", faturamentoAdicional: "" },
  });

  const money = (name: "rbt12Atual" | "faturamentoAdicional") => masked(register(name), maskBrl);

  return (
    <div className="space-y-6">
      <Card>
        <form onSubmit={handleSubmit((values) => setParams(toSimulacaoParams(values)))} noValidate className="grid gap-5 sm:grid-cols-3 sm:items-start">
          <Field id="anexo" label="Anexo" error={errors.anexo?.message}>
            <select {...register("anexo")} {...describedBy("anexo", { error: errors.anexo?.message })} className={inputClass}>
              {ANEXOS.map((anexo) => (
                <option key={anexo} value={anexo}>
                  {ANEXO_LABELS[anexo]}
                </option>
              ))}
            </select>
          </Field>
          <Field id="rbt12-atual" label="RBT12 de hoje" error={errors.rbt12Atual?.message} hint="Receita bruta dos últimos 12 meses.">
            <MoneyInput>
              <input
                type="text"
                inputMode="numeric"
                placeholder="0,00"
                {...money("rbt12Atual")}
                {...describedBy("rbt12-atual", { error: errors.rbt12Atual?.message, hint: true })}
                className={inputClass}
              />
            </MoneyInput>
          </Field>
          <Field id="adicional" label="E se eu faturar a mais" error={errors.faturamentoAdicional?.message}>
            <MoneyInput>
              <input
                type="text"
                inputMode="numeric"
                placeholder="0,00"
                {...money("faturamentoAdicional")}
                {...describedBy("adicional", { error: errors.faturamentoAdicional?.message })}
                className={inputClass}
              />
            </MoneyInput>
          </Field>
          <div className="sm:col-span-3">
            <Button type="submit" busy={simulacao.isFetching}>
              Simular
            </Button>
          </div>
        </form>
      </Card>

      {simulacao.isError && <Notice tone="error">{simulacao.error.message}</Notice>}
      {simulacao.data && <Resultado simulacao={simulacao.data} adicional={params!.faturamentoAdicional} />}
    </div>
  );
}

function Resultado({ simulacao, adicional }: { simulacao: Simulacao; adicional: number }) {
  const { atual, projetado } = simulacao;
  return (
    <section aria-live="polite" className="space-y-6">
      <div className="grid gap-4 sm:grid-cols-2">
        <CenarioCard titulo="Hoje" cenario={atual} />
        <CenarioCard titulo={`Faturando ${formatBrl(adicional)} a mais`} cenario={projetado} />
      </div>

      {projetado.acimaDoLimite ? (
        <Notice tone="error">
          Com {formatBrl(projetado.rbt12)} a empresa passa do limite de R$ 4.800.000,00 e sai do Simples Nacional.
        </Notice>
      ) : (
        <Notice tone={simulacao.mudouDeFaixa ? "warn" : "info"}>
          {simulacao.mudouDeFaixa
            ? `Muda da ${atual.faixa}ª para a ${projetado.faixa}ª faixa.`
            : `Continua na ${atual.faixa}ª faixa.`}{" "}
          {variacao(simulacao.diferencaAliquotaEfetiva ?? 0)}
          {simulacao.impostoSobreAdicional !== null && (
            <>
              , e o DAS sobre o valor a mais fica perto de <strong>{formatBrl(simulacao.impostoSobreAdicional)}</strong>
            </>
          )}
          .
        </Notice>
      )}
      {projetado.acimaDoSublimite && !projetado.acimaDoLimite && (
        <Notice tone="warn">
          Acima de R$ 3.600.000,00 o ICMS e o ISS saem do DAS e são pagos à parte. Esta estimativa não separa esses
          tributos.
        </Notice>
      )}

      <TableWrap>
        <table className="w-full min-w-xl border-collapse">
          <caption className="px-4 pt-3 text-left text-sm font-semibold">{ANEXO_LABELS[simulacao.anexo]}</caption>
          <thead className="border-b border-slate-200 bg-slate-50">
            <tr>
              <th scope="col" className={thClass}>Faixa</th>
              <th scope="col" className={thClass}>RBT12</th>
              <th scope="col" className={`${thClass} text-right`}>Nominal</th>
              <th scope="col" className={`${thClass} text-right`}>Parcela a deduzir</th>
            </tr>
          </thead>
          <tbody className="divide-y divide-slate-100">
            {simulacao.faixas.map((faixa) => {
              const marcas = [faixa.numero === atual.faixa && "hoje", faixa.numero === projetado.faixa && "simulado"].filter(Boolean);
              return (
                <tr key={faixa.numero} className={marcas.length > 0 ? "bg-accent-soft/60" : undefined}>
                  <td className={tdClass}>
                    <span className="flex items-center gap-2">
                      {faixa.numero}ª
                      {marcas.map((marca) => (
                        <Tag key={String(marca)} tone={marca === "hoje" ? "neutral" : "accent"}>
                          {marca}
                        </Tag>
                      ))}
                    </span>
                  </td>
                  <td className={`${tdClass} tabular-nums`}>
                    {formatBrl(faixa.receitaDe)} a {formatBrl(faixa.receitaAte)}
                  </td>
                  <td className={`${tdClass} text-right tabular-nums`}>{formatPercent(faixa.aliquotaNominal)}</td>
                  <td className={`${tdClass} text-right tabular-nums`}>{formatBrl(faixa.parcelaADeduzir)}</td>
                </tr>
              );
            })}
          </tbody>
        </table>
      </TableWrap>
    </section>
  );
}

// no Anexo II a efetiva cai ao entrar na 6ª faixa, então a frase precisa dos três casos
function variacao(diferenca: number): string {
  if (diferenca === 0) return "A alíquota efetiva não muda";
  return `A alíquota efetiva ${diferenca > 0 ? "sobe" : "cai"} ${formatPontos(diferenca)}`;
}

function CenarioCard({ titulo, cenario }: { titulo: string; cenario: Cenario }) {
  return (
    <Card>
      <h2 className="text-sm font-medium text-slate-600">{titulo}</h2>
      <p className="mt-1 text-sm tabular-nums">RBT12 {formatBrl(cenario.rbt12)}</p>
      {cenario.aliquotaEfetiva === null ? (
        <p className="mt-3 text-lg font-semibold text-red-800">Fora do Simples</p>
      ) : (
        <>
          <p className="mt-3 text-3xl font-semibold tabular-nums text-accent-strong">{formatPercent(cenario.aliquotaEfetiva)}</p>
          <p className="text-sm text-slate-600">
            efetiva na {cenario.faixa}ª faixa (nominal {formatPercent(cenario.aliquotaNominal ?? 0)})
          </p>
        </>
      )}
    </Card>
  );
}
