// CNPJ numérico ou alfanumérico (IN RFB 2.229/2024): 12 caracteres de base, letras maiúsculas ou
// números, e 2 dígitos verificadores. No cálculo, cada caractere vale o código ASCII menos 48.

const PESOS_PRIMEIRO = [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
const PESOS_SEGUNDO = [6, ...PESOS_PRIMEIRO];

export function normalizeCnpj(value: string): string {
  return value.replace(/[.\/\-\s]/g, "").toUpperCase();
}

function digito(base: string, pesos: number[]): string {
  const soma = pesos.reduce((total, peso, i) => total + (base.charCodeAt(i) - 48) * peso, 0);
  const resto = soma % 11;
  return resto < 2 ? "0" : String(11 - resto);
}

export function isValidCnpj(value: string): boolean {
  const cnpj = normalizeCnpj(value);
  if (!/^[A-Z0-9]{12}\d{2}$/.test(cnpj)) return false;
  if (new Set(cnpj).size === 1) return false;
  const primeiro = digito(cnpj.slice(0, 12), PESOS_PRIMEIRO);
  const segundo = digito(cnpj.slice(0, 12) + primeiro, PESOS_SEGUNDO);
  return cnpj.endsWith(primeiro + segundo);
}

// máscara aplicada enquanto a pessoa digita: 00.000.000/0000-00
export function formatCnpj(value: string): string {
  const chars = value.toUpperCase().replace(/[^A-Z0-9]/g, "").slice(0, 14);
  const partes = [chars.slice(0, 2), chars.slice(2, 5), chars.slice(5, 8), chars.slice(8, 12), chars.slice(12, 14)];
  const separadores = [".", ".", "/", "-"];
  return partes.reduce((texto, parte, i) => (parte ? texto + (i > 0 ? separadores[i - 1] : "") + parte : texto), "");
}
