import { z } from "zod";
import { parseBrl } from "@/lib/money";

/** Campo de moeda com máscara ("1.234,56"). Vazio ou fora do formato é recusado. */
export const moneyField = (required: string) =>
  z
    .string()
    .trim()
    .min(1, { error: required, abort: true })
    // abort: sem número válido, as regras de valor mínimo e máximo nem rodam
    .refine((value) => !Number.isNaN(parseBrl(value)), { error: "Valor inválido. Use o formato 1.234,56.", abort: true });
