import { act, fireEvent, render, screen, waitFor } from "@testing-library/react";
import { afterEach, describe, expect, it, vi } from "vitest";
import type { IAtualizacaoDeStatus } from "@/@types/ICalculo";
import { atualizacao, calculoAceitoDeExemplo } from "@/Testes/_mocks/calculo";
import Home from "@/app/page";
import { acompanharCalculo } from "@/services/calculoHub";
import StoreProvider from "@/store/StoreProvider";

vi.mock("@/services/calculoHub", () => ({ acompanharCalculo: vi.fn(() => () => {}) }));

describe("Home", () => {
  afterEach(() => {
    vi.unstubAllGlobals();
  });

  it("percorre todos os estados até mostrar a soma", async () => {
    vi.stubGlobal(
      "fetch",
      vi.fn().mockResolvedValue(
        new Response(JSON.stringify({ success: true, data: calculoAceitoDeExemplo }), {
          status: 202,
        }),
      ),
    );
    render(
      <StoreProvider>
        <Home />
      </StoreProvider>,
    );
    const anuncio = () =>
      screen.getAllByRole("status").find((item) => item.tagName === "P")?.textContent;

    fireEvent.change(screen.getByLabelText("Primeira parcela"), { target: { value: "6" } });
    fireEvent.change(screen.getByLabelText("Segunda parcela"), { target: { value: "3" } });
    fireEvent.click(screen.getByRole("button", { name: "Calcular" }));
    expect(anuncio()).toBe("Cálculo solicitado");

    await waitFor(() => expect(anuncio()).toBe("Cálculo na fila"));

    const aoAtualizar = vi.mocked(acompanharCalculo).mock.calls[0][1] as (
      dados: IAtualizacaoDeStatus,
    ) => void;
    act(() => aoAtualizar(atualizacao("Processing")));
    expect(anuncio()).toBe("Cálculo em processamento");

    act(() => aoAtualizar(atualizacao("Completed", { soma: 9 })));
    expect(anuncio()).toBe("Cálculo pronto");
    expect(screen.getByLabelText("Soma").textContent).toBe("9");
  });
});
