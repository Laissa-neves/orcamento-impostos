import { z } from "zod";
import { isValidCnpj, normalizeCnpj } from "@/lib/cnpj";
import { aceitaFatorR } from "@/lib/tax-rules";
import { ANEXOS, REGIMES } from "@/lib/types";

export const clienteSchema = z
  .object({
    razaoSocial: z
      .string()
      .trim()
      .min(1, "Informe a razão social.")
      .min(3, "A razão social precisa ter pelo menos 3 letras.")
      .max(150, "A razão social passa de 150 caracteres."),
    // com ou sem máscara, numérico ou alfanumérico; os dígitos verificadores precisam conferir
    cnpj: z.string().trim().min(1, "Informe o CNPJ.").refine(isValidCnpj, "CNPJ inválido. Confira os números."),
    regime: z.enum(REGIMES, "Escolha o regime tributário."),
    anexo: z.union([z.enum(ANEXOS), z.literal("")], "Anexo inválido."),
    sujeitoAoFatorR: z.boolean(),
  })
  .superRefine((cliente, ctx) => {
    if (cliente.regime === "SimplesNacional" && cliente.anexo === "") {
      ctx.addIssue({ code: "custom", path: ["anexo"], message: "Escolha o anexo do Simples Nacional." });
    }
    if (cliente.sujeitoAoFatorR && !aceitaFatorR(cliente.regime, cliente.anexo)) {
      ctx.addIssue({
        code: "custom",
        path: ["sujeitoAoFatorR"],
        message: "O Fator R só vale para os Anexos III e V do Simples Nacional.",
      });
    }
  });
export type ClienteForm = z.infer<typeof clienteSchema>;

export const clienteDefaults: ClienteForm = { razaoSocial: "", cnpj: "", regime: "SimplesNacional", anexo: "", sujeitoAoFatorR: false };

export interface ClientePayload {
  razaoSocial: string;
  cnpj: string;
  regime: ClienteForm["regime"];
  anexo: Exclude<ClienteForm["anexo"], ""> | null;
  sujeitoAoFatorR: boolean;
}

// anexo e Fator R só seguem para a API quando o regime e o anexo admitem
export function toClientePayload(form: ClienteForm): ClientePayload {
  const simples = form.regime === "SimplesNacional";
  return {
    razaoSocial: form.razaoSocial,
    cnpj: normalizeCnpj(form.cnpj),
    regime: form.regime,
    anexo: simples && form.anexo !== "" ? form.anexo : null,
    sujeitoAoFatorR: form.sujeitoAoFatorR && aceitaFatorR(form.regime, form.anexo),
  };
}
