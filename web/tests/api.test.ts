import { afterEach, describe, expect, it, vi } from "vitest";
import { ApiError, api, pdfUrl, toFormPath } from "@/lib/api";
import { applyApiFieldErrors } from "@/lib/form-errors";
import { masked } from "@/lib/masked-register";
import { maskBrl } from "@/lib/money";

afterEach(() => vi.unstubAllGlobals());

const resposta = (status: number, body: unknown) =>
  vi.fn().mockResolvedValue(new Response(body === null ? null : JSON.stringify(body), { status }));

describe("cliente da API", () => {
  it("traz a mensagem e os campos do erro", async () => {
    vi.stubGlobal("fetch", resposta(400, { error: "CNPJ inválido.", fields: { cnpj: "CNPJ inválido." } }));
    const erro = await api.clientes().catch((e) => e);
    expect(erro).toBeInstanceOf(ApiError);
    expect(erro).toMatchObject({ status: 400, message: "CNPJ inválido.", fields: { cnpj: "CNPJ inválido." } });
  });

  it("sem a API no ar, avisa em português", async () => {
    vi.stubGlobal("fetch", vi.fn().mockRejectedValue(new TypeError("fetch failed")));
    await expect(api.orcamentos()).rejects.toMatchObject({ status: 0, message: expect.stringContaining("API") });
  });

  it("exclusão com 204 não tenta ler corpo", async () => {
    vi.stubGlobal("fetch", resposta(204, null));
    await expect(api.excluirCliente(1)).resolves.toBeUndefined();
  });

  it("simulação vai pela query string", async () => {
    const fetch = resposta(200, {});
    vi.stubGlobal("fetch", fetch);
    await api.simular({ anexo: "III", rbt12Atual: 300000.5, faturamentoAdicional: 200000 });
    expect(fetch.mock.calls[0][0]).toMatch(/\/simples\/simulacao\?anexo=III&rbt12Atual=300000\.5&faturamentoAdicional=200000$/);
  });

  it("monta o endereço do PDF", () => {
    expect(pdfUrl(7)).toMatch(/\/orcamentos\/7\/pdf$/);
  });
});

describe("erros por campo", () => {
  it("converte o caminho do item da API para o do formulário", () => {
    expect(toFormPath("itens[2].valorUnitario")).toBe("itens.2.valorUnitario");
    expect(toFormPath("rbt12")).toBe("rbt12");
  });

  it("leva para o formulário só os campos que ele tem", () => {
    const setError = vi.fn();
    const erro = new ApiError(400, "x", { "itens[0].quantidade": "A quantidade vai de 1 a 100.000.", outro: "y" });
    expect(applyApiFieldErrors(erro, setError, (path) => path.startsWith("itens."))).toBe(true);
    expect(setError).toHaveBeenCalledExactlyOnceWith("itens.0.quantidade", { message: "A quantidade vai de 1 a 100.000." });
    expect(applyApiFieldErrors(new Error("rede"), setError, () => true)).toBe(false);
  });
});

describe("masked", () => {
  it("aplica a máscara antes de entregar o evento ao React Hook Form", async () => {
    const onChange = vi.fn().mockResolvedValue(undefined);
    const campo = masked({ name: "rbt12", onChange, onBlur: vi.fn(), ref: vi.fn() }, maskBrl);
    const event = { target: { value: "123456" } } as React.ChangeEvent<HTMLInputElement>;
    await campo.onChange(event);
    expect(onChange).toHaveBeenCalledWith(expect.objectContaining({ target: { value: "1.234,56" } }));
  });
});
