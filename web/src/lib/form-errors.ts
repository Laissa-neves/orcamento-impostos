import type { FieldValues, Path, UseFormSetError } from "react-hook-form";
import { ApiError, toFormPath } from "./api";

/**
 * Leva os erros por campo devolvidos pela API para os campos do formulário.
 * Devolve true se algum erro foi parar em um campo.
 */
export function applyApiFieldErrors<T extends FieldValues>(
  error: unknown,
  setError: UseFormSetError<T>,
  isFormField: (path: string) => boolean,
): boolean {
  if (!(error instanceof ApiError) || !error.fields) return false;
  let applied = false;
  for (const [field, message] of Object.entries(error.fields)) {
    const path = toFormPath(field);
    if (isFormField(path)) {
      setError(path as Path<T>, { message });
      applied = true;
    }
  }
  return applied;
}
