import { ANEXOS, type Anexo, type Regime } from "./types";

// regras dos campos que dependem do regime e do anexo; as mesmas que o domínio da API confere

export const LIMITE_SIMPLES = 4_800_000;
export const SUBLIMITE_ICMS_ISS = 3_600_000;

export function anexosDoRegime(regime: Regime | ""): readonly Anexo[] {
  return regime === "SimplesNacional" ? ANEXOS : [];
}

export function aceitaFatorR(regime: Regime | "", anexo: Anexo | ""): boolean {
  return regime === "SimplesNacional" && (anexo === "III" || anexo === "V");
}

export interface CamposDeReceita {
  /** RBT12 ou início de atividade */
  receita: boolean;
  /** folha de salários dos últimos 12 meses */
  folha: boolean;
}

export function camposDeReceita(cliente: { regime: Regime | ""; sujeitoAoFatorR: boolean }): CamposDeReceita {
  const simples = cliente.regime === "SimplesNacional";
  return { receita: simples, folha: simples && cliente.sujeitoAoFatorR };
}
