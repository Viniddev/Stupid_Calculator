import { afterEach, beforeEach, describe, expect, it, vi } from "vitest";
import { calculoAceitoDeExemplo } from "@/Testes/_mocks/calculo";
import { ROTA_AGENDAR_CALCULO, URL_DA_API_DE_ENFILEIRAMENTO } from "@/constants/calculo";
import { agendarCalculo } from "@/services/calculoApi";

const fetchSimulado = vi.fn();

function responder(status: number, corpo: unknown) {
  fetchSimulado.mockResolvedValue(new Response(JSON.stringify(corpo), { status }));
}

describe("agendarCalculo", () => {
  beforeEach(() => {
    vi.stubGlobal("fetch", fetchSimulado);
  });

  afterEach(() => {
    vi.unstubAllGlobals();
    fetchSimulado.mockReset();
  });

  it("envia as parcelas em JSON por POST para a API de enfileiramento", async () => {
    responder(202, { success: true, data: calculoAceitoDeExemplo });

    await agendarCalculo({ primeiraParcela: 6, segundaParcela: 3 });

    expect(fetchSimulado).toHaveBeenCalledWith(
      `${URL_DA_API_DE_ENFILEIRAMENTO}${ROTA_AGENDAR_CALCULO}`,
      {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ primeiraParcela: 6, segundaParcela: 3 }),
      },
    );
  });

  it("devolve o cálculo aceito quando a API responde 202", async () => {
    responder(202, { success: true, data: calculoAceitoDeExemplo });

    const resposta = await agendarCalculo({ primeiraParcela: 6, segundaParcela: 3 });

    expect(resposta).toEqual({ success: true, data: calculoAceitoDeExemplo });
  });

  it("devolve a mensagem do envelope quando a API recusa", async () => {
    responder(503, { success: false, message: "Não foi possível enfileirar o cálculo." });

    const resposta = await agendarCalculo({ primeiraParcela: 6, segundaParcela: 3 });

    expect(resposta).toEqual({ success: false, message: "Não foi possível enfileirar o cálculo." });
  });

  it("rejeita quando a API não está acessível", async () => {
    fetchSimulado.mockRejectedValue(new TypeError("Failed to fetch"));

    await expect(agendarCalculo({ primeiraParcela: 6, segundaParcela: 3 })).rejects.toThrow(
      TypeError,
    );
  });
});
