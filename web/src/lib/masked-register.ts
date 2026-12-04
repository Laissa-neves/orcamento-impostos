import type { ChangeEvent } from "react";
import type { UseFormRegisterReturn } from "react-hook-form";

/**
 * Aplica a máscara no campo antes de o React Hook Form ler o valor. Assim a validação
 * sempre vê o texto já mascarado, e não o que acabou de ser digitado.
 */
export function masked<T extends string>(registration: UseFormRegisterReturn<T>, mask: (value: string) => string) {
  return {
    ...registration,
    onChange: (event: ChangeEvent<HTMLInputElement>) => {
      event.target.value = mask(event.target.value);
      return registration.onChange(event);
    },
  };
}
