import type { z } from "zod";

/** Primeiro erro de cada campo, como o zodResolver entrega ao React Hook Form. */
export function errosPorCampo(schema: z.ZodType, data: unknown): Record<string, string> {
  const result = schema.safeParse(data);
  const erros: Record<string, string> = {};
  for (const issue of result.error?.issues ?? []) {
    const path = issue.path.join(".");
    erros[path] ??= issue.message;
  }
  return erros;
}
