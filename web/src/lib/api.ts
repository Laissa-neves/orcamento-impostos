import type { ClientePayload } from "@/schemas/cliente";
import type { OrcamentoPayload } from "@/schemas/orcamento";
import type { Anexo, Cliente, Orcamento, OrcamentoResumo, Simulacao } from "./types";

export const API_URL = process.env.NEXT_PUBLIC_API_URL ?? "http://localhost:5080";

export class ApiError extends Error {
  constructor(
    public status: number,
    message: string,
    // erros por campo devolvidos pela validação da API
    public fields?: Record<string, string>,
  ) {
    super(message);
  }
}

async function request<T>(path: string, init?: RequestInit): Promise<T> {
  let response: Response;
  try {
    response = await fetch(`${API_URL}${path}`, init);
  } catch {
    throw new ApiError(0, "Não foi possível falar com a API. Confira se ela está rodando.");
  }

  if (response.status === 204) return undefined as T;
  const body = await response.json().catch(() => null);
  if (!response.ok) {
    throw new ApiError(response.status, body?.error ?? "Erro inesperado.", body?.fields ?? undefined);
  }
  return body as T;
}

const json = (method: string, data: unknown): RequestInit => ({
  method,
  headers: { "Content-Type": "application/json" },
  body: JSON.stringify(data),
});

/** A API aponta itens como "itens[0].quantidade"; o formulário usa "itens.0.quantidade". */
export function toFormPath(field: string): string {
  return field.replace(/\[(\d+)\]/g, ".$1");
}

export const pdfUrl = (id: number) => `${API_URL}/orcamentos/${id}/pdf`;

export const api = {
  clientes: () => request<Cliente[]>("/clientes"),
  criarCliente: (data: ClientePayload) => request<Cliente>("/clientes", json("POST", data)),
  excluirCliente: (id: number) => request<void>(`/clientes/${id}`, { method: "DELETE" }),

  orcamentos: () => request<OrcamentoResumo[]>("/orcamentos"),
  orcamento: (id: number) => request<Orcamento>(`/orcamentos/${id}`),
  criarOrcamento: (data: OrcamentoPayload) => request<Orcamento>("/orcamentos", json("POST", data)),

  simular: (params: { anexo: Anexo; rbt12Atual: number; faturamentoAdicional: number }) =>
    request<Simulacao>(
      `/simples/simulacao?${new URLSearchParams({
        anexo: params.anexo,
        rbt12Atual: String(params.rbt12Atual),
        faturamentoAdicional: String(params.faturamentoAdicional),
      })}`,
    ),
};
