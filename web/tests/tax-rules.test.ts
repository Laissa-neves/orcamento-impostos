import { describe, expect, it } from "vitest";
import { aceitaFatorR, anexosDoRegime, camposDeReceita } from "@/lib/tax-rules";

describe("campos que dependem do regime e do anexo", () => {
  it("só o Simples tem anexos", () => {
    expect(anexosDoRegime("SimplesNacional")).toEqual(["I", "II", "III", "IV", "V"]);
    expect(anexosDoRegime("LucroPresumido")).toEqual([]);
    expect(anexosDoRegime("LucroReal")).toEqual([]);
    expect(anexosDoRegime("")).toEqual([]);
  });

  it("Fator R só aparece nos Anexos III e V do Simples", () => {
    expect(aceitaFatorR("SimplesNacional", "III")).toBe(true);
    expect(aceitaFatorR("SimplesNacional", "V")).toBe(true);
    for (const anexo of ["I", "II", "IV", ""] as const) expect(aceitaFatorR("SimplesNacional", anexo)).toBe(false);
    expect(aceitaFatorR("LucroReal", "III")).toBe(false);
  });

  it("o orçamento pede receita no Simples e folha só com Fator R", () => {
    expect(camposDeReceita({ regime: "SimplesNacional", sujeitoAoFatorR: false })).toEqual({ receita: true, folha: false });
    expect(camposDeReceita({ regime: "SimplesNacional", sujeitoAoFatorR: true })).toEqual({ receita: true, folha: true });
    expect(camposDeReceita({ regime: "LucroPresumido", sujeitoAoFatorR: true })).toEqual({ receita: false, folha: false });
    expect(camposDeReceita({ regime: "", sujeitoAoFatorR: false })).toEqual({ receita: false, folha: false });
  });
});
