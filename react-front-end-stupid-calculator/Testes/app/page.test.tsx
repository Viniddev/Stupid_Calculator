import { fireEvent, render, screen, waitFor } from "@testing-library/react";
import { afterEach, describe, expect, it, vi } from "vitest";
import { calculoAceitoDeExemplo } from "@/Testes/_mocks/calculo";
import Home from "@/app/page";
import StoreProvider from "@/store/StoreProvider";

describe("Home", () => {
  afterEach(() => {
    vi.unstubAllGlobals();
  });

  it("mostra o cálculo na fila depois que a API de enfileiramento aceita", async () => {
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
  });
});
