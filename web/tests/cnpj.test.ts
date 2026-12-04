import { describe, expect, it } from "vitest";
import { formatCnpj, isValidCnpj, normalizeCnpj } from "@/lib/cnpj";

describe("isValidCnpj", () => {
  it.each(["70.513.218/0001-25", "70513218000125", "19.526.907/0001-17", "20.107.337/0001-00"])(
    "aceita o numérico %s",
    (cnpj) => expect(isValidCnpj(cnpj)).toBe(true),
  );

  it.each(["QM.7R2.K5T/0001-16", "qm7r2k5t000116", "8Z.4NW.61P/0001-06"])("aceita o alfanumérico %s", (cnpj) =>
    expect(isValidCnpj(cnpj)).toBe(true),
  );

  it.each([
    ["70.513.218/0001-26", "dígito errado"],
    ["QM.7R2.K5T/0001-61", "dígitos trocados"],
    ["QM.7R2.K5T/0001-1A", "letra no dígito verificador"],
    ["7051321800012", "13 caracteres"],
    ["00.000.000/0000-00", "todos iguais"],
    ["", "vazio"],
  ])("recusa %s (%s)", (cnpj) => expect(isValidCnpj(cnpj)).toBe(false));
});

describe("formatCnpj", () => {
  it("aplica a máscara enquanto a pessoa digita", () => {
    expect(formatCnpj("70")).toBe("70");
    expect(formatCnpj("705")).toBe("70.5");
    expect(formatCnpj("70513218")).toBe("70.513.218");
    expect(formatCnpj("705132180001")).toBe("70.513.218/0001");
    expect(formatCnpj("70513218000125")).toBe("70.513.218/0001-25");
  });

  it("passa letras para maiúsculas, descarta o resto e corta em 14", () => {
    expect(formatCnpj("qm7r2k5t000116")).toBe("QM.7R2.K5T/0001-16");
    expect(formatCnpj("70.513.218/0001-25999")).toBe("70.513.218/0001-25");
    expect(formatCnpj("7a#b")).toBe("7A.B");
  });

  it("normaliza tirando só a pontuação da máscara", () => {
    expect(normalizeCnpj("qm.7r2.k5t/0001-16")).toBe("QM7R2K5T000116");
  });
});
