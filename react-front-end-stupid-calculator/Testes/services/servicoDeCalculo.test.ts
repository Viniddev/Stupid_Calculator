import { describe, expect, it, vi } from "vitest";
import { CALCULO_ID } from "@/Testes/_mocks/calculo";
import { agendarCalculo } from "@/services/calculoApi";
import { servicoDeCalculo } from "@/services/servicoDeCalculo";

describe("servicoDeCalculo", () => {
  it("solicita o cálculo pela API de enfileiramento", () => {
    expect(servicoDeCalculo.solicitar).toBe(agendarCalculo);
  });

  it("não envia atualizações enquanto não houver hub", () => {
    const aoAtualizar = vi.fn();

    const cancelar = servicoDeCalculo.acompanhar(CALCULO_ID, aoAtualizar);
    cancelar();

    expect(aoAtualizar).not.toHaveBeenCalled();
  });
});
