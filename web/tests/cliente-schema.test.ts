import { describe, expect, it } from "vitest";
import { errosPorCampo } from "./helpers";
import { type ClienteForm, clienteDefaults, clienteSchema, toClientePayload } from "@/schemas/cliente";

const valido: ClienteForm = {
  razaoSocial: "Padaria Trigo Dourado Ltda",
  cnpj: "70.513.218/0001-25",
  regime: "SimplesNacional",
  anexo: "I",
  sujeitoAoFatorR: false,
};

const erros = (form: Partial<ClienteForm>) => errosPorCampo(clienteSchema, { ...valido, ...form });

describe("clienteSchema", () => {
  it("aceita cliente do Simples com anexo", () => {
    expect(clienteSchema.safeParse(valido).success).toBe(true);
  });

  it("aceita CNPJ alfanumérico e cliente fora do Simples sem anexo", () => {
    expect(erros({ cnpj: "QM.7R2.K5T/0001-16", regime: "LucroReal", anexo: "" })).toEqual({});
  });

  it("valida o CNPJ pelos dígitos verificadores", () => {
    expect(erros({ cnpj: "70.513.218/0001-26" })).toEqual({ cnpj: "CNPJ inválido. Confira os números." });
    expect(erros({ cnpj: "" })).toEqual({ cnpj: "Informe o CNPJ." });
  });

  it("Simples exige anexo", () => {
    expect(erros({ anexo: "" })).toEqual({ anexo: "Escolha o anexo do Simples Nacional." });
  });

  it("Fator R só com Anexo III ou V", () => {
    expect(erros({ anexo: "V", sujeitoAoFatorR: true })).toEqual({});
    expect(erros({ anexo: "I", sujeitoAoFatorR: true })).toEqual({
      sujeitoAoFatorR: "O Fator R só vale para os Anexos III e V do Simples Nacional.",
    });
  });

  it("mostra os erros dos campos e da regra de uma vez", () => {
    expect(Object.keys(erros({ razaoSocial: "ab", anexo: "" }))).toEqual(["razaoSocial", "anexo"]);
  });

  it("recusa razão social curta e regime desconhecido", () => {
    expect(erros({ razaoSocial: "  " })).toEqual({ razaoSocial: "Informe a razão social." });
    expect(erros({ regime: "Mei" as ClienteForm["regime"] })).toHaveProperty("regime", "Escolha o regime tributário.");
  });

  it("o formulário começa no Simples, sem anexo", () => {
    expect(clienteDefaults.regime).toBe("SimplesNacional");
    expect(erros(clienteDefaults)).toHaveProperty("anexo");
  });
});

describe("toClientePayload", () => {
  it("manda o CNPJ sem máscara e o anexo do Simples", () => {
    expect(toClientePayload({ ...valido, anexo: "III", sujeitoAoFatorR: true })).toEqual({
      razaoSocial: "Padaria Trigo Dourado Ltda",
      cnpj: "70513218000125",
      regime: "SimplesNacional",
      anexo: "III",
      sujeitoAoFatorR: true,
    });
  });

  it("fora do Simples descarta anexo e Fator R que tenham ficado no formulário", () => {
    const payload = toClientePayload({ ...valido, regime: "LucroPresumido", anexo: "III", sujeitoAoFatorR: true });
    expect(payload.anexo).toBeNull();
    expect(payload.sujeitoAoFatorR).toBe(false);
  });
});
