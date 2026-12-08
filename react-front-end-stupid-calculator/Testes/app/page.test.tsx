import { act, fireEvent, render, screen } from "@testing-library/react";
import { describe, expect, it, vi } from "vitest";
import Home from "@/app/page";
import { ATRASO_SIMULADO_EM_MS } from "@/constants/calculo";
import StoreProvider from "@/store/StoreProvider";

async function avancar() {
  await act(() => vi.advanceTimersByTimeAsync(ATRASO_SIMULADO_EM_MS));
}

describe("Home", () => {
  it("percorre todos os estados até mostrar a soma", async () => {
    vi.useFakeTimers();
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

    await avancar();
    expect(anuncio()).toBe("Cálculo na fila");

    await avancar();
    expect(anuncio()).toBe("Cálculo em processamento");

    await avancar();
    expect(anuncio()).toBe("Cálculo pronto");
    expect(screen.getByLabelText("Soma").textContent).toBe("9");
  });
});
