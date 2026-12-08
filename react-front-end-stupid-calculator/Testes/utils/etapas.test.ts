import { describe, expect, it } from "vitest";
import type { StatusDoCalculo } from "@/@types/ICalculo";
import { montarEtapas } from "@/utils/etapas";

function situacoes(status: StatusDoCalculo | null, enviando = false) {
  return montarEtapas(status, enviando).map((etapa) => etapa.situacao);
}

describe("montarEtapas", () => {
  it("deixa tudo pendente antes do envio", () => {
    expect(situacoes(null)).toEqual(["pendente", "pendente", "pendente", "pendente"]);
  });

  it("destaca a solicitação enquanto envia", () => {
    expect(situacoes(null, true)).toEqual(["atual", "pendente", "pendente", "pendente"]);
  });

  it("destaca a fila quando o status é Queued", () => {
    expect(situacoes("Queued")).toEqual(["concluida", "atual", "pendente", "pendente"]);
  });

  it("destaca o processamento quando o status é Processing", () => {
    expect(situacoes("Processing")).toEqual([
      "concluida",
      "concluida",
      "atual",
      "pendente",
    ]);
  });

  it("conclui todas as etapas quando o status é Completed", () => {
    expect(situacoes("Completed")).toEqual([
      "concluida",
      "concluida",
      "concluida",
      "concluida",
    ]);
  });

  it("marca a última etapa como falha quando o status é Failed", () => {
    const etapas = montarEtapas("Failed", false);

    expect(etapas.map((etapa) => etapa.situacao)).toEqual([
      "concluida",
      "concluida",
      "concluida",
      "falhou",
    ]);
    expect(etapas[3].rotulo).toBe("Cálculo falhou");
  });
});
