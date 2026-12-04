"use client";

import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import Link from "next/link";
import { useRouter } from "next/navigation";
import { useFieldArray, useForm, useWatch } from "react-hook-form";
import { Button, Card, Field, FieldError, MoneyInput, Notice, describedBy, inputClass } from "@/components/ui";
import { api } from "@/lib/api";
import { applyApiFieldErrors } from "@/lib/form-errors";
import { masked } from "@/lib/masked-register";
import { ANEXO_LABELS, REGIME_LABELS } from "@/lib/labels";
import { formatBrl, maskBrl } from "@/lib/money";
import { camposDeReceita } from "@/lib/tax-rules";
import {
  MESES_ANTERIORES,
  type OrcamentoForm,
  novoItem,
  orcamentoDefaults,
  orcamentoSchema,
  toOrcamentoPayload,
  totalDosItens,
} from "@/schemas/orcamento";

const CAMPOS_DE_TOPO = new Set(Object.keys(orcamentoDefaults));
const ehCampoDoFormulario = (path: string) => CAMPOS_DE_TOPO.has(path) || /^itens\.\d+\.\w+$/.test(path);

export function NovoOrcamentoForm() {
  const router = useRouter();
  const queryClient = useQueryClient();
  const clientes = useQuery({ queryKey: ["clientes"], queryFn: api.clientes });

  const {
    register,
    handleSubmit,
    setValue,
    setError,
    control,
    formState: { errors },
  } = useForm<OrcamentoForm>({ resolver: zodResolver(orcamentoSchema), defaultValues: orcamentoDefaults });
  const { fields, append, remove } = useFieldArray({ control, name: "itens" });

  const [clienteId, regime, sujeitoAoFatorR, modoReceita, mesesAnteriores, itens] = useWatch({
    control,
    name: ["clienteId", "regime", "sujeitoAoFatorR", "modoReceita", "mesesAnteriores", "itens"],
  });
  const cliente = clientes.data?.find((item) => String(item.id) === clienteId);
  const campos = camposDeReceita({ regime, sujeitoAoFatorR });
  const total = totalDosItens(itens);

  const criar = useMutation({
    mutationFn: (form: OrcamentoForm) => api.criarOrcamento(toOrcamentoPayload(form)),
    onSuccess: async (orcamento) => {
      await queryClient.invalidateQueries({ queryKey: ["orcamentos"] });
      router.push(`/orcamentos/${orcamento.id}`);
    },
    onError: (error) => applyApiFieldErrors(error, setError, ehCampoDoFormulario),
  });

  const money = (name: "rbt12" | "receitaAcumulada" | "folha12Meses" | `itens.${number}.valorUnitario`) =>
    masked(register(name), maskBrl);

  if (clientes.isPending) return <p className="text-sm text-slate-600">Carregando clientes...</p>;
  if (clientes.isError) return <Notice tone="error">{clientes.error.message}</Notice>;
  if (clientes.data.length === 0) {
    return (
      <Notice tone="info">
        Cadastre um cliente antes.{" "}
        <Link href="/clientes" className="font-semibold text-accent underline">
          Ir para clientes
        </Link>
      </Notice>
    );
  }

  return (
    <form onSubmit={handleSubmit((values) => criar.mutate(values))} noValidate className="space-y-6">
      <Card>
        <h2 className="text-lg font-semibold">Cliente e título</h2>
        <div className="mt-4 grid gap-5 sm:grid-cols-2">
          <Field id="cliente" label="Cliente" error={errors.clienteId?.message}>
            <select
              {...register("clienteId", {
                // o regime e o Fator R do cliente decidem quais campos de receita aparecem
                onChange: (event) => {
                  const escolhido = clientes.data.find((item) => String(item.id) === event.target.value);
                  setValue("regime", escolhido?.regime ?? "");
                  setValue("sujeitoAoFatorR", escolhido?.sujeitoAoFatorR ?? false);
                },
              })}
              {...describedBy("cliente", { error: errors.clienteId?.message })}
              className={inputClass}
            >
              <option value="">Escolha o cliente</option>
              {clientes.data.map((item) => (
                <option key={item.id} value={item.id}>
                  {item.razaoSocial}
                </option>
              ))}
            </select>
          </Field>
          <Field id="titulo" label="Título" error={errors.titulo?.message}>
            <input
              type="text"
              {...register("titulo")}
              {...describedBy("titulo", { error: errors.titulo?.message })}
              className={inputClass}
            />
          </Field>
        </div>
        {cliente && (
          <p className="mt-3 text-sm text-slate-600">
            {REGIME_LABELS[cliente.regime]}
            {cliente.anexo && `, ${ANEXO_LABELS[cliente.anexo]}`}
            {cliente.sujeitoAoFatorR && ", sujeito ao Fator R"}.
          </p>
        )}
      </Card>

      <Card>
        <div className="flex items-baseline justify-between gap-4">
          <h2 className="text-lg font-semibold">Itens</h2>
          <p className="text-sm text-slate-600">
            Total: <strong className="tabular-nums text-ink">{formatBrl(total)}</strong>
          </p>
        </div>
        <ol className="mt-4 space-y-4">
          {fields.map((field, index) => {
            const erro = errors.itens?.[index];
            return (
              <li key={field.id} className="grid gap-3 rounded-md border border-slate-200 p-3 sm:grid-cols-[minmax(0,1fr)_6rem_10rem_auto] sm:items-start">
                <Field id={`item-${index}-descricao`} label={`Item ${index + 1}`} error={erro?.descricao?.message}>
                  <input
                    type="text"
                    {...register(`itens.${index}.descricao`)}
                    {...describedBy(`item-${index}-descricao`, { error: erro?.descricao?.message })}
                    className={inputClass}
                  />
                </Field>
                <Field id={`item-${index}-quantidade`} label="Qtd." error={erro?.quantidade?.message}>
                  <input
                    type="number"
                    inputMode="numeric"
                    min={1}
                    step={1}
                    {...register(`itens.${index}.quantidade`, { valueAsNumber: true })}
                    {...describedBy(`item-${index}-quantidade`, { error: erro?.quantidade?.message })}
                    className={`${inputClass} text-right tabular-nums`}
                  />
                </Field>
                <Field id={`item-${index}-valor`} label="Valor unitário" error={erro?.valorUnitario?.message}>
                  <MoneyInput>
                    <input
                      type="text"
                      inputMode="numeric"
                      placeholder="0,00"
                      {...money(`itens.${index}.valorUnitario`)}
                      {...describedBy(`item-${index}-valor`, { error: erro?.valorUnitario?.message })}
                      className={inputClass}
                    />
                  </MoneyInput>
                </Field>
                <Button
                  type="button"
                  variant="secondary"
                  className="sm:mt-7"
                  onClick={() => remove(index)}
                  disabled={fields.length === 1}
                  aria-label={`Remover item ${index + 1}`}
                >
                  Remover
                </Button>
              </li>
            );
          })}
        </ol>
        <FieldError id="itens-erro" message={errors.itens?.message ?? errors.itens?.root?.message} />
        <Button type="button" variant="secondary" className="mt-4" onClick={() => append(novoItem())} disabled={fields.length >= 50}>
          Adicionar item
        </Button>
      </Card>

      {cliente && !campos.receita && (
        <Notice tone="info">
          Cliente do {REGIME_LABELS[cliente.regime]}: o orçamento sai sem estimativa de imposto. O cálculo cobre só o
          Simples Nacional.
        </Notice>
      )}

      {campos.receita && (
        <Card>
          <h2 className="text-lg font-semibold">Receita para o cálculo do Simples</h2>
          <fieldset className="mt-4">
            <legend className="mb-1.5 text-sm font-medium">Tempo de atividade</legend>
            <div className="grid gap-3 sm:grid-cols-2">
              {(
                [
                  ["rbt12", "12 meses ou mais", "Usa a receita bruta dos últimos 12 meses (RBT12)."],
                  ["inicio", "Menos de 12 meses", "O RBT12 é proporcional aos meses de atividade."],
                ] as const
              ).map(([valor, titulo, texto]) => (
                <label
                  key={valor}
                  className="flex cursor-pointer gap-3 rounded-md border border-slate-300 bg-white p-3 has-checked:border-accent has-checked:bg-accent-soft"
                >
                  <input type="radio" value={valor} {...register("modoReceita")} className="mt-0.5 size-4 accent-accent" />
                  <span>
                    <span className="block text-sm font-semibold">{titulo}</span>
                    <span className="block text-sm text-slate-600">{texto}</span>
                  </span>
                </label>
              ))}
            </div>
          </fieldset>

          <div className="mt-5 grid gap-5 sm:grid-cols-2">
            {modoReceita === "rbt12" && (
              <Field id="rbt12" label="Receita bruta dos últimos 12 meses" error={errors.rbt12?.message} hint="Sem contar o mês do orçamento.">
                <MoneyInput>
                  <input
                    type="text"
                    inputMode="numeric"
                    placeholder="0,00"
                    {...money("rbt12")}
                    {...describedBy("rbt12", { error: errors.rbt12?.message, hint: true })}
                    className={inputClass}
                  />
                </MoneyInput>
              </Field>
            )}

            {modoReceita === "inicio" && (
              <>
                <Field
                  id="meses"
                  label="Meses completos de atividade"
                  error={errors.mesesAnteriores?.message}
                  hint="Antes do mês do orçamento. Zero é o primeiro mês."
                >
                  <select
                    {...register("mesesAnteriores")}
                    {...describedBy("meses", { error: errors.mesesAnteriores?.message, hint: true })}
                    className={inputClass}
                  >
                    {MESES_ANTERIORES.map((meses) => (
                      <option key={meses} value={meses}>
                        {meses}
                      </option>
                    ))}
                  </select>
                </Field>
                {mesesAnteriores === "0" ? (
                  <p className="self-center text-sm text-slate-600">
                    No primeiro mês, o RBT12 é o valor deste orçamento vezes 12.
                  </p>
                ) : (
                  <Field id="receita-acumulada" label="Receita desses meses" error={errors.receitaAcumulada?.message}>
                    <MoneyInput>
                      <input
                        type="text"
                        inputMode="numeric"
                        placeholder="0,00"
                        {...money("receitaAcumulada")}
                        {...describedBy("receita-acumulada", { error: errors.receitaAcumulada?.message })}
                        className={inputClass}
                      />
                    </MoneyInput>
                  </Field>
                )}
              </>
            )}

            {campos.folha && (
              <Field
                id="folha"
                label="Folha de salários dos últimos 12 meses"
                error={errors.folha12Meses?.message}
                hint="Salários, pró-labore e encargos. Define o anexo pelo Fator R."
              >
                <MoneyInput>
                  <input
                    type="text"
                    inputMode="numeric"
                    placeholder="0,00"
                    {...money("folha12Meses")}
                    {...describedBy("folha", { error: errors.folha12Meses?.message, hint: true })}
                    className={inputClass}
                  />
                </MoneyInput>
              </Field>
            )}
          </div>
        </Card>
      )}

      {criar.isError && <Notice tone="error">{criar.error.message}</Notice>}

      <Button type="submit" busy={criar.isPending}>
        {criar.isPending ? "Calculando..." : "Criar orçamento"}
      </Button>
    </form>
  );
}
