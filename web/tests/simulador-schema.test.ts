import { describe, expect, it } from "vitest";
import { simuladorSchema, toSimulacaoParams } from "@/schemas/simulador";

const valido = { anexo: "III", rbt12Atual: "300.000,00", faturamentoAdicional: "200.000,00" } as const;

const primeiroErro = (form: Record<string, string>) =>
  simuladorSchema.safeParse({ ...valido, ...form }).error?.issues[0].message;

describe("simuladorSchema", () => {
  it("aceita RBT12 zero, de empresa sem faturamento ainda", () => {
    expect(simuladorSchema.safeParse({ ...valido, rbt12Atual: "0,00" }).success).toBe(true);
  });

  it("recusa RBT12 de hoje acima do limite", () => {
    expect(primeiroErro({ rbt12Atual: "4.800.000,01" })).toBe(
      "Acima de R$ 4.800.000,00 a empresa já está fora do Simples Nacional.",
    );
  });

  it("faturamento a mais precisa ser positivo e até 100 milhões", () => {
    expect(primeiroErro({ faturamentoAdicional: "" })).toBe("Informe quanto a mais pretende faturar.");
    expect(primeiroErro({ faturamentoAdicional: "0,00" })).toBe("O faturamento precisa ser maior que zero.");
    expect(primeiroErro({ faturamentoAdicional: "100.000.000,01" })).toBe(
      "O faturamento simulado passa de R$ 100.000.000,00.",
    );
  });

  it("recusa anexo fora da lista", () => {
    expect(primeiroErro({ anexo: "VI" })).toBe("Escolha o anexo.");
  });

  it("converte para os parâmetros da API", () => {
    expect(toSimulacaoParams(valido)).toEqual({ anexo: "III", rbt12Atual: 300000, faturamentoAdicional: 200000 });
  });
});
