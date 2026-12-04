import { z } from "zod";
import { parseBrl } from "@/lib/money";
import { LIMITE_SIMPLES } from "@/lib/tax-rules";
import { ANEXOS } from "@/lib/types";
import { moneyField } from "./money";

export const simuladorSchema = z.object({
  anexo: z.enum(ANEXOS, "Escolha o anexo."),
  rbt12Atual: moneyField("Informe a receita bruta dos últimos 12 meses.").refine(
    (value) => parseBrl(value) <= LIMITE_SIMPLES,
    "Acima de R$ 4.800.000,00 a empresa já está fora do Simples Nacional.",
  ),
  faturamentoAdicional: moneyField("Informe quanto a mais pretende faturar.")
    .refine((value) => parseBrl(value) > 0, "O faturamento precisa ser maior que zero.")
    .refine((value) => parseBrl(value) <= 100_000_000, "O faturamento simulado passa de R$ 100.000.000,00."),
});
export type SimuladorForm = z.infer<typeof simuladorSchema>;

export function toSimulacaoParams(form: SimuladorForm) {
  return {
    anexo: form.anexo,
    rbt12Atual: parseBrl(form.rbt12Atual),
    faturamentoAdicional: parseBrl(form.faturamentoAdicional),
  };
}
