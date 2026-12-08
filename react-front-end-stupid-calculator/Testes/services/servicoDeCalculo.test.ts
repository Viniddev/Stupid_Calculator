import { describe, expect, it } from "vitest";
import { agendarCalculo } from "@/services/calculoApi";
import { acompanharCalculo } from "@/services/calculoHub";
import { servicoDeCalculo } from "@/services/servicoDeCalculo";

describe("servicoDeCalculo", () => {
  it("solicita o cálculo pela API de enfileiramento", () => {
    expect(servicoDeCalculo.solicitar).toBe(agendarCalculo);
  });

  it("acompanha o cálculo pelo hub da API de notificação", () => {
    expect(servicoDeCalculo.acompanhar).toBe(acompanharCalculo);
  });
});
