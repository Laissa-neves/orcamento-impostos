import { z } from "zod";
import { parseBrl } from "@/lib/money";
import { LIMITE_SIMPLES, camposDeReceita } from "@/lib/tax-rules";
import { REGIMES } from "@/lib/types";
import { moneyField } from "./money";

export const MESES_ANTERIORES = Array.from({ length: 12 }, (_, i) => String(i));

export const itemSchema = z.object({
  descricao: z.string().trim().min(1, "Descreva o item.").max(200, "A descrição passa de 200 caracteres."),
  quantidade: z
    .number("Informe a quantidade.")
    .int("Use um número inteiro.")
    .min(1, "A quantidade mínima é 1.")
    .max(100_000, "A quantidade máxima é 100.000."),
  valorUnitario: moneyField("Informe o valor unitário.")
    .refine((value) => parseBrl(value) > 0, "O valor precisa ser maior que zero.")
    .refine((value) => parseBrl(value) <= 10_000_000, "O valor unitário passa de R$ 10.000.000,00."),
});
export type ItemForm = z.infer<typeof itemSchema>;

export const novoItem = (): ItemForm => ({ descricao: "", quantidade: 1, valorUnitario: "" });

export const orcamentoSchema = z
  .object({
    clienteId: z.string().min(1, "Escolha o cliente."),
    // copiados do cliente escolhido; decidem quais campos de receita aparecem
    regime: z.union([z.enum(REGIMES), z.literal("")]),
    sujeitoAoFatorR: z.boolean(),
    titulo: z
      .string()
      .trim()
      .min(1, "Dê um título ao orçamento.")
      .min(3, "O título precisa ter pelo menos 3 letras.")
      .max(120, "O título passa de 120 caracteres."),
    itens: z.array(itemSchema).min(1, "Inclua pelo menos um item.").max(50, "O orçamento aceita até 50 itens."),
    modoReceita: z.enum(["rbt12", "inicio"]),
    rbt12: z.string(),
    mesesAnteriores: z.string(),
    receitaAcumulada: z.string(),
    folha12Meses: z.string(),
  })
  .superRefine(
    (form, ctx) => {
      const campos = camposDeReceita(form);
      const exigir = (path: string, value: string, message: string) => {
        const result = moneyField(message).safeParse(value ?? "");
        if (!result.success) ctx.addIssue({ code: "custom", path: [path], message: result.error.issues[0].message });
        return result.success;
      };

      if (campos.receita && form.modoReceita === "rbt12") {
        if (exigir("rbt12", form.rbt12, "Informe a receita bruta dos últimos 12 meses.") && parseBrl(form.rbt12) > LIMITE_SIMPLES) {
          ctx.addIssue({
            code: "custom",
            path: ["rbt12"],
            message: "Acima de R$ 4.800.000,00 a empresa sai do Simples Nacional.",
          });
        }
      }

      if (campos.receita && form.modoReceita === "inicio") {
        if (!MESES_ANTERIORES.includes(form.mesesAnteriores)) {
          ctx.addIssue({ code: "custom", path: ["mesesAnteriores"], message: "Escolha quantos meses a empresa tem." });
        } else if (form.mesesAnteriores !== "0") {
          exigir("receitaAcumulada", form.receitaAcumulada, "Informe a receita desses meses.");
        }
      }

      if (campos.folha) exigir("folha12Meses", form.folha12Meses, "Informe a folha de salários dos últimos 12 meses.");
    },
    // roda mesmo com erro em outro campo, para mostrar tudo de uma vez
    { when: () => true },
  );
export type OrcamentoForm = z.infer<typeof orcamentoSchema>;

export const orcamentoDefaults: OrcamentoForm = {
  clienteId: "",
  regime: "",
  sujeitoAoFatorR: false,
  titulo: "",
  itens: [novoItem()],
  modoReceita: "rbt12",
  rbt12: "",
  mesesAnteriores: "0",
  receitaAcumulada: "",
  folha12Meses: "",
};

export interface OrcamentoPayload {
  clienteId: number;
  titulo: string;
  itens: { descricao: string; quantidade: number; valorUnitario: number }[];
  rbt12: number | null;
  inicioDeAtividade: { mesesAnteriores: number; receitaAcumulada: number } | null;
  folha12Meses: number | null;
}

// só vão para a API os campos que valem para o cliente escolhido
export function toOrcamentoPayload(form: OrcamentoForm): OrcamentoPayload {
  const campos = camposDeReceita(form);
  const meses = Number(form.mesesAnteriores);
  return {
    clienteId: Number(form.clienteId),
    titulo: form.titulo,
    itens: form.itens.map((item) => ({
      descricao: item.descricao,
      quantidade: item.quantidade,
      valorUnitario: parseBrl(item.valorUnitario),
    })),
    rbt12: campos.receita && form.modoReceita === "rbt12" ? parseBrl(form.rbt12) : null,
    inicioDeAtividade:
      campos.receita && form.modoReceita === "inicio"
        ? { mesesAnteriores: meses, receitaAcumulada: meses === 0 ? 0 : parseBrl(form.receitaAcumulada) }
        : null,
    folha12Meses: campos.folha ? parseBrl(form.folha12Meses) : null,
  };
}

/** Soma dos itens como a API faz: cada item arredondado em centavos. Item incompleto conta zero. */
export function totalDosItens(itens: Partial<ItemForm>[]): number {
  const centavos = itens.reduce((soma, item) => {
    const valor = parseBrl(item.valorUnitario ?? "");
    const quantidade = Number(item.quantidade);
    if (Number.isNaN(valor) || !Number.isInteger(quantidade) || quantidade < 1) return soma;
    return soma + Math.round(valor * 100) * quantidade;
  }, 0);
  return centavos / 100;
}
