import { describe, expect, it } from "vitest";
import { errosPorCampo } from "./helpers";
import {
  type OrcamentoForm,
  orcamentoDefaults,
  orcamentoSchema,
  toOrcamentoPayload,
  totalDosItens,
} from "@/schemas/orcamento";

const simples: OrcamentoForm = {
  ...orcamentoDefaults,
  clienteId: "3",
  regime: "SimplesNacional",
  titulo: "Pacote de exames",
  itens: [
    { descricao: "Consulta", quantidade: 4, valorUnitario: "250,00" },
    { descricao: "Exame", quantidade: 3, valorUnitario: "1.000,00" },
  ],
  rbt12: "500.000,00",
};

const erros = (form: Partial<OrcamentoForm>) => errosPorCampo(orcamentoSchema, { ...simples, ...form });

describe("orcamentoSchema", () => {
  it("aceita orçamento do Simples com RBT12", () => {
    expect(erros({})).toEqual({});
  });

  it("exige cliente, título e ao menos um item", () => {
    expect(erros({ clienteId: "", titulo: "", itens: [] })).toEqual({
      clienteId: "Escolha o cliente.",
      titulo: "Dê um título ao orçamento.",
      itens: "Inclua pelo menos um item.",
    });
  });

  it("aponta o campo da linha do item", () => {
    const itens = [simples.itens[0], { descricao: " ", quantidade: Number.NaN, valorUnitario: "0,00" }];
    expect(erros({ itens })).toEqual({
      "itens.1.descricao": "Descreva o item.",
      "itens.1.quantidade": "Informe a quantidade.",
      "itens.1.valorUnitario": "O valor precisa ser maior que zero.",
    });
  });

  it("recusa quantidade quebrada e valor fora da máscara", () => {
    const itens = [{ descricao: "Hora", quantidade: 1.5, valorUnitario: "10" }];
    expect(erros({ itens })).toEqual({
      "itens.0.quantidade": "Use um número inteiro.",
      "itens.0.valorUnitario": "Valor inválido. Use o formato 1.234,56.",
    });
  });

  it("Simples exige RBT12 até o limite de 4,8 milhões", () => {
    expect(erros({ rbt12: "" })).toEqual({ rbt12: "Informe a receita bruta dos últimos 12 meses." });
    expect(erros({ rbt12: "4.800.000,00" })).toEqual({});
    expect(erros({ rbt12: "4.800.000,01" })).toEqual({ rbt12: "Acima de R$ 4.800.000,00 a empresa sai do Simples Nacional." });
    expect(erros({ rbt12: "0,00" })).toEqual({});
  });

  it("mostra o erro da receita junto com o dos itens", () => {
    expect(Object.keys(erros({ titulo: "", rbt12: "" }))).toEqual(["titulo", "rbt12"]);
  });

  it("início de atividade troca o RBT12 pelos meses e pela receita acumulada", () => {
    expect(erros({ modoReceita: "inicio", rbt12: "", mesesAnteriores: "0" })).toEqual({});
    expect(erros({ modoReceita: "inicio", rbt12: "", mesesAnteriores: "3", receitaAcumulada: "" })).toEqual({
      receitaAcumulada: "Informe a receita desses meses.",
    });
    expect(erros({ modoReceita: "inicio", mesesAnteriores: "3", receitaAcumulada: "75.000,00" })).toEqual({});
    expect(erros({ modoReceita: "inicio", mesesAnteriores: "12" })).toEqual({
      mesesAnteriores: "Escolha quantos meses a empresa tem.",
    });
  });

  it("folha só é exigida com Fator R", () => {
    expect(erros({ sujeitoAoFatorR: true })).toEqual({ folha12Meses: "Informe a folha de salários dos últimos 12 meses." });
    expect(erros({ sujeitoAoFatorR: true, folha12Meses: "150.000,00" })).toEqual({});
    expect(erros({ sujeitoAoFatorR: false, folha12Meses: "lixo" })).toEqual({});
  });

  it("fora do Simples não pede receita nem folha", () => {
    expect(erros({ regime: "LucroPresumido", rbt12: "", folha12Meses: "", sujeitoAoFatorR: false })).toEqual({});
  });
});

describe("toOrcamentoPayload", () => {
  it("converte os valores e manda só o RBT12", () => {
    expect(toOrcamentoPayload({ ...simples, mesesAnteriores: "5", receitaAcumulada: "1,00", folha12Meses: "9,99" })).toEqual({
      clienteId: 3,
      titulo: "Pacote de exames",
      itens: [
        { descricao: "Consulta", quantidade: 4, valorUnitario: 250 },
        { descricao: "Exame", quantidade: 3, valorUnitario: 1000 },
      ],
      rbt12: 500000,
      inicioDeAtividade: null,
      folha12Meses: null,
    });
  });

  it("início de atividade vai sem RBT12; no primeiro mês a receita acumulada é zero", () => {
    const payload = toOrcamentoPayload({ ...simples, modoReceita: "inicio", mesesAnteriores: "0", receitaAcumulada: "9,99" });
    expect(payload.rbt12).toBeNull();
    expect(payload.inicioDeAtividade).toEqual({ mesesAnteriores: 0, receitaAcumulada: 0 });

    const terceiro = toOrcamentoPayload({ ...simples, modoReceita: "inicio", mesesAnteriores: "3", receitaAcumulada: "75.000,00" });
    expect(terceiro.inicioDeAtividade).toEqual({ mesesAnteriores: 3, receitaAcumulada: 75000 });
  });

  it("com Fator R manda a folha", () => {
    expect(toOrcamentoPayload({ ...simples, sujeitoAoFatorR: true, folha12Meses: "150.000,00" }).folha12Meses).toBe(150000);
  });

  it("fora do Simples não manda nada de receita, mesmo que o formulário tenha sobra", () => {
    const payload = toOrcamentoPayload({ ...simples, regime: "LucroReal", sujeitoAoFatorR: true, folha12Meses: "1,00" });
    expect(payload).toMatchObject({ rbt12: null, inicioDeAtividade: null, folha12Meses: null });
  });
});

describe("totalDosItens", () => {
  it("soma em centavos, como a API", () => {
    expect(totalDosItens(simples.itens)).toBe(4000);
    expect(totalDosItens([{ descricao: "a", quantidade: 3, valorUnitario: "0,10" }])).toBe(0.3);
  });

  it("ignora a linha ainda incompleta", () => {
    expect(totalDosItens([...simples.itens, { descricao: "", quantidade: Number.NaN, valorUnitario: "" }])).toBe(4000);
  });
});
