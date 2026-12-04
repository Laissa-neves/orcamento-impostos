"use client";

import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { useForm, useWatch } from "react-hook-form";
import { Button, Card, Field, Notice, describedBy, inputClass } from "@/components/ui";
import { api } from "@/lib/api";
import { formatCnpj } from "@/lib/cnpj";
import { applyApiFieldErrors } from "@/lib/form-errors";
import { masked } from "@/lib/masked-register";
import { ANEXO_LABELS, REGIME_LABELS } from "@/lib/labels";
import { aceitaFatorR, anexosDoRegime } from "@/lib/tax-rules";
import { REGIMES } from "@/lib/types";
import { type ClienteForm, clienteDefaults, clienteSchema, toClientePayload } from "@/schemas/cliente";

const CAMPOS = new Set(Object.keys(clienteDefaults));

export function NovoClienteForm() {
  const queryClient = useQueryClient();
  const {
    register,
    handleSubmit,
    setValue,
    setError,
    reset,
    control,
    formState: { errors },
  } = useForm<ClienteForm>({ resolver: zodResolver(clienteSchema), defaultValues: clienteDefaults });

  const regime = useWatch({ control, name: "regime" });
  const anexo = useWatch({ control, name: "anexo" });
  const anexos = anexosDoRegime(regime);
  const mostraFatorR = aceitaFatorR(regime, anexo);

  const criar = useMutation({
    mutationFn: (form: ClienteForm) => api.criarCliente(toClientePayload(form)),
    onSuccess: () => {
      reset(clienteDefaults);
      return queryClient.invalidateQueries({ queryKey: ["clientes"] });
    },
    onError: (error) => applyApiFieldErrors(error, setError, (path) => CAMPOS.has(path)),
  });

  return (
    <Card>
      <h2 className="text-lg font-semibold">Novo cliente</h2>
      <form onSubmit={handleSubmit((values) => criar.mutate(values))} noValidate className="mt-4 space-y-5">
        <Field id="razao-social" label="Razão social" error={errors.razaoSocial?.message}>
          <input
            type="text"
            autoComplete="organization"
            {...register("razaoSocial")}
            {...describedBy("razao-social", { error: errors.razaoSocial?.message })}
            className={inputClass}
          />
        </Field>

        <Field id="cnpj" label="CNPJ" error={errors.cnpj?.message} hint="Numérico ou alfanumérico. A máscara entra sozinha.">
          <input
            type="text"
            autoCapitalize="characters"
            placeholder="00.000.000/0000-00"
            {...masked(register("cnpj"), formatCnpj)}
            {...describedBy("cnpj", { error: errors.cnpj?.message, hint: true })}
            className={`${inputClass} font-mono`}
          />
        </Field>

        <Field id="regime" label="Regime tributário" error={errors.regime?.message}>
          <select
            {...register("regime", {
              // fora do Simples não existe anexo nem Fator R
              onChange: (event) => {
                if (event.target.value !== "SimplesNacional") {
                  setValue("anexo", "");
                  setValue("sujeitoAoFatorR", false);
                }
              },
            })}
            {...describedBy("regime", { error: errors.regime?.message })}
            className={inputClass}
          >
            {REGIMES.map((item) => (
              <option key={item} value={item}>
                {REGIME_LABELS[item]}
              </option>
            ))}
          </select>
        </Field>

        {anexos.length > 0 && (
          <Field
            id="anexo"
            label="Anexo do Simples"
            error={errors.anexo?.message}
            hint="Define a tabela de alíquotas usada no orçamento."
          >
            <select
              {...register("anexo", {
                onChange: (event) => {
                  if (!aceitaFatorR(regime, event.target.value)) setValue("sujeitoAoFatorR", false);
                },
              })}
              {...describedBy("anexo", { error: errors.anexo?.message, hint: true })}
              className={inputClass}
            >
              <option value="">Escolha o anexo</option>
              {anexos.map((item) => (
                <option key={item} value={item}>
                  {ANEXO_LABELS[item]}
                </option>
              ))}
            </select>
          </Field>
        )}

        {mostraFatorR && (
          <div>
            <label className="flex cursor-pointer items-start gap-3 rounded-md border border-slate-300 p-3 has-checked:border-accent has-checked:bg-accent-soft">
              <input type="checkbox" {...register("sujeitoAoFatorR")} className="mt-0.5 size-4 accent-accent" />
              <span>
                <span className="block text-sm font-semibold">Atividade sujeita ao Fator R</span>
                <span className="block text-sm text-slate-600">
                  O anexo de cada orçamento sai da folha de salários: 28% ou mais da receita, Anexo III; abaixo, Anexo V.
                </span>
              </span>
            </label>
            {errors.sujeitoAoFatorR && (
              <p role="alert" className="mt-1.5 text-sm font-medium text-red-700">
                {errors.sujeitoAoFatorR.message}
              </p>
            )}
          </div>
        )}

        {criar.isError && <Notice tone="error">{criar.error.message}</Notice>}
        {criar.isSuccess && <Notice tone="success">Cliente {criar.data.razaoSocial} cadastrado.</Notice>}

        <Button type="submit" busy={criar.isPending}>
          {criar.isPending ? "Salvando..." : "Cadastrar cliente"}
        </Button>
      </form>
    </Card>
  );
}
