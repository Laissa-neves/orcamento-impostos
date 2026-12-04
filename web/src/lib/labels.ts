import type { Anexo, Regime } from "./types";

export const REGIME_LABELS: Record<Regime, string> = {
  SimplesNacional: "Simples Nacional",
  LucroPresumido: "Lucro Presumido",
  LucroReal: "Lucro Real",
};

export const ANEXO_LABELS: Record<Anexo, string> = {
  I: "Anexo I: comércio",
  II: "Anexo II: indústria",
  III: "Anexo III: serviços",
  IV: "Anexo IV: serviços com CPP à parte",
  V: "Anexo V: serviços intelectuais",
};

const dateOnly = new Intl.DateTimeFormat("pt-BR", { dateStyle: "short", timeZone: "America/Sao_Paulo" });

export const formatDate = (iso: string) => dateOnly.format(new Date(iso));
