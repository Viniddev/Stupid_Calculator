import { beforeEach, describe, expect, it, vi } from "vitest";
import type { IParcelas } from "@/@types/ICalculo";
import { MENSAGENS } from "@/constants/calculo";
import { criarCalculoSimulado } from "@/services/calculoSimulado";

const ATRASO = 100;

async function solicitar(parcelas: IParcelas) {
  const servico = criarCalculoSimulado(ATRASO);
  const pedido = servico.solicitar(parcelas);
  await vi.advanceTimersByTimeAsync(ATRASO);

  const resposta = await pedido;

  if (!resposta.success) {
    throw new Error(resposta.message);
  }

  return { servico, aceito: resposta.data };
}

describe("criarCalculoSimulado", () => {
  beforeEach(() => {
    vi.useFakeTimers();
  });

  it("aceita o pedido já na fila", async () => {
    const { aceito } = await solicitar({ primeiraParcela: 6, segundaParcela: 3 });

    expect(aceito.status).toBe("Queued");
    expect(aceito.calculoId).not.toBe("");
  });

  it("passa por Processing e conclui com a soma", async () => {
    const { servico, aceito } = await solicitar({ primeiraParcela: 6, segundaParcela: 3 });
    const aoAtualizar = vi.fn();

    servico.acompanhar(aceito.calculoId, aoAtualizar);
    await vi.advanceTimersByTimeAsync(ATRASO * 2);

    expect(aoAtualizar.mock.calls.map(([evento]) => [evento.status, evento.soma])).toEqual([
      ["Processing", null],
      ["Completed", 9],
    ]);
  });

  it.each([
    { primeiraParcela: 2147483647, segundaParcela: 1 },
    { primeiraParcela: -2147483648, segundaParcela: -1 },
  ])("falha quando a soma de $primeiraParcela e $segundaParcela estoura", async (parcelas) => {
    const { servico, aceito } = await solicitar(parcelas);
    const aoAtualizar = vi.fn();

    servico.acompanhar(aceito.calculoId, aoAtualizar);
    await vi.advanceTimersByTimeAsync(ATRASO * 2);

    expect(aoAtualizar).toHaveBeenLastCalledWith(
      expect.objectContaining({
        status: "Failed",
        soma: null,
        motivo: MENSAGENS.somaForaDoLimite,
      }),
    );
  });

  it("não envia mais nada depois de cancelado", async () => {
    const { servico, aceito } = await solicitar({ primeiraParcela: 1, segundaParcela: 1 });
    const aoAtualizar = vi.fn();

    const cancelar = servico.acompanhar(aceito.calculoId, aoAtualizar);
    cancelar();
    await vi.advanceTimersByTimeAsync(ATRASO * 2);

    expect(aoAtualizar).not.toHaveBeenCalled();
  });

  it("ignora um calculoId desconhecido", async () => {
    const { servico } = await solicitar({ primeiraParcela: 1, segundaParcela: 1 });
    const aoAtualizar = vi.fn();

    const cancelar = servico.acompanhar("desconhecido", aoAtualizar);
    await vi.advanceTimersByTimeAsync(ATRASO * 2);
    cancelar();

    expect(aoAtualizar).not.toHaveBeenCalled();
  });
});
