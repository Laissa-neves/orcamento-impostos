export const REGIMES = ["SimplesNacional", "LucroPresumido", "LucroReal"] as const;
export type Regime = (typeof REGIMES)[number];

export const ANEXOS = ["I", "II", "III", "IV", "V"] as const;
export type Anexo = (typeof ANEXOS)[number];

export interface Cliente {
  id: number;
  razaoSocial: string;
  cnpj: string;
  regime: Regime;
  anexo: Anexo | null;
  sujeitoAoFatorR: boolean;
  criadoEm: string;
}

export interface ItemOrcamento {
  descricao: string;
  quantidade: number;
  valorUnitario: number;
  valorTotal: number;
}

export interface TributacaoSimples {
  anexo: Anexo;
  rbt12: number;
  inicioDeAtividade: boolean;
  folha12Meses: number | null;
  fatorR: number | null;
  faixa: number;
  aliquotaNominal: number;
  parcelaADeduzir: number;
  aliquotaEfetiva: number;
  impostoEstimado: number;
}

export interface Orcamento {
  id: number;
  titulo: string;
  criadoEm: string;
  cliente: { id: number; razaoSocial: string; cnpj: string };
  itens: ItemOrcamento[];
  valorTotal: number;
  regime: Regime;
  simples: TributacaoSimples | null;
}

export interface OrcamentoResumo {
  id: number;
  titulo: string;
  criadoEm: string;
  clienteId: number;
  razaoSocial: string;
  regime: Regime;
  valorTotal: number;
  impostoEstimado: number | null;
}

export interface Faixa {
  numero: number;
  receitaDe: number;
  receitaAte: number;
  aliquotaNominal: number;
  parcelaADeduzir: number;
}

export interface Cenario {
  rbt12: number;
  acimaDoLimite: boolean;
  acimaDoSublimite: boolean;
  faixa: number | null;
  aliquotaNominal: number | null;
  parcelaADeduzir: number | null;
  aliquotaEfetiva: number | null;
}

export interface Simulacao {
  anexo: Anexo;
  atual: Cenario;
  projetado: Cenario;
  mudouDeFaixa: boolean;
  diferencaAliquotaEfetiva: number | null;
  impostoSobreAdicional: number | null;
  faixas: Faixa[];
}
