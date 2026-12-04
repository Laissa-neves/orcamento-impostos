const MAX_DIGITS = 15;

const brl = new Intl.NumberFormat("pt-BR", { style: "currency", currency: "BRL" });
const grouped = new Intl.NumberFormat("pt-BR", { minimumFractionDigits: 2, maximumFractionDigits: 2 });

/**
 * Máscara de moeda para campo de texto: os dígitos digitados viram centavos.
 * "123456" vira "1.234,56"; "5" vira "0,05". Sem dígitos, devolve "".
 */
export function maskBrl(input: string): string {
  const digits = input.replace(/\D/g, "");
  if (digits === "") return "";
  const trimmed = (digits.replace(/^0+/, "") || "0").slice(0, MAX_DIGITS);
  const cents = trimmed.padStart(3, "0");
  const inteiro = cents.slice(0, -2).replace(/\B(?=(\d{3})+(?!\d))/g, ".");
  return `${inteiro},${cents.slice(-2)}`;
}

/** Converte "1.234,56" em 1234.56. Texto fora do formato da máscara vira NaN. */
export function parseBrl(value: string): number {
  if (!/^\d{1,3}(\.\d{3})*,\d{2}$/.test(value)) return Number.NaN;
  return Number(value.replace(/\./g, "").replace(",", "."));
}

/** Número para o formato da máscara, usado para preencher o campo. */
export function toMaskedBrl(value: number): string {
  return grouped.format(value);
}

/** "R$ 1.234,56", com espaço comum depois do símbolo. */
export function formatBrl(value: number): string {
  return brl.format(value).replace(/ /g, " ");
}

/** 0.09972 vira "9,97%" (2 casas) ou "9,9720%" (4 casas). */
export function formatPercent(fraction: number, digits = 2): string {
  const number = new Intl.NumberFormat("pt-BR", { minimumFractionDigits: digits, maximumFractionDigits: digits });
  return `${number.format(fraction * 100)}%`;
}

/** Diferença entre duas alíquotas em pontos percentuais: 0.01892 vira "1,89 p.p.". */
export function formatPontos(fraction: number): string {
  const number = new Intl.NumberFormat("pt-BR", { minimumFractionDigits: 2, maximumFractionDigits: 2 });
  return `${number.format(Math.abs(fraction) * 100)} p.p.`;
}
