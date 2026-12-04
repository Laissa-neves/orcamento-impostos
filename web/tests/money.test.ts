import { describe, expect, it } from "vitest";
import { formatBrl, formatPercent, formatPontos, maskBrl, parseBrl, toMaskedBrl } from "@/lib/money";

describe("maskBrl", () => {
  it("trata os dígitos como centavos", () => {
    expect(maskBrl("5")).toBe("0,05");
    expect(maskBrl("50")).toBe("0,50");
    expect(maskBrl("500")).toBe("5,00");
    expect(maskBrl("123456")).toBe("1.234,56");
    expect(maskBrl("480000000")).toBe("4.800.000,00");
  });

  it("refaz a máscara a cada tecla, inclusive ao apagar", () => {
    expect(maskBrl("1.234,567")).toBe("12.345,67");
    expect(maskBrl("1.234,5")).toBe("123,45");
    expect(maskBrl("0,0")).toBe("0,00");
  });

  it("ignora letras e símbolos e tira zeros à esquerda", () => {
    expect(maskBrl("R$ 12a3")).toBe("1,23");
    expect(maskBrl("000012")).toBe("0,12");
    expect(maskBrl("0")).toBe("0,00");
    expect(maskBrl("abc")).toBe("");
    expect(maskBrl("")).toBe("");
  });

  it("limita a 15 dígitos", () => {
    expect(maskBrl("12345678901234567")).toBe("1.234.567.890.123,45");
  });
});

describe("parseBrl", () => {
  it("lê o formato da máscara", () => {
    expect(parseBrl("1.234,56")).toBe(1234.56);
    expect(parseBrl("0,00")).toBe(0);
    expect(parseBrl("4.800.000,00")).toBe(4_800_000);
  });

  it.each(["", "1234,56", "1,234.56", "12,5", "1.23,00", "abc"])("recusa %s", (texto) =>
    expect(parseBrl(texto)).toBeNaN(),
  );

  it("volta igual ao passar pela máscara", () => {
    for (const valor of [0.01, 9.9, 1234.56, 4_800_000]) expect(parseBrl(toMaskedBrl(valor))).toBe(valor);
  });
});

describe("formatação", () => {
  it("moeda com espaço comum depois do símbolo", () => {
    expect(formatBrl(1316.3)).toBe("R$ 1.316,30");
    expect(formatBrl(0)).toBe("R$ 0,00");
  });

  it("percentual com as casas pedidas", () => {
    expect(formatPercent(0.09972)).toBe("9,97%");
    expect(formatPercent(0.09972, 4)).toBe("9,9720%");
    expect(formatPercent(0.155)).toBe("15,50%");
  });

  it("diferença em pontos percentuais, sem sinal", () => {
    expect(formatPontos(0.01892)).toBe("1,89 p.p.");
    expect(formatPontos(-0.02325)).toBe("2,33 p.p.");
  });
});
