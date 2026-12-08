import { act, screen } from "@testing-library/react";
import { describe, expect, it } from "vitest";
import LinhaDoTempoDoCalculo from "@/components/linhaDoTempoDoCalculo/linhaDoTempoDoCalculo";
import { calculoAceito, statusAtualizado } from "@/store/slices/calculoSlice";
import { atualizacao, calculoAceitoDeExemplo } from "../../_mocks/calculo";
import { renderizarComStore } from "../../_setup/renderizarComStore";

function textosDasEtapas() {
  return screen.getAllByRole("listitem").map((item) => item.textContent);
}

describe("LinhaDoTempoDoCalculo", () => {
  it("lista as quatro etapas pendentes, sem anunciar nada", () => {
    renderizarComStore(<LinhaDoTempoDoCalculo />);

    expect(textosDasEtapas()).toEqual([
      "Cálculo solicitado: pendente",
      "Cálculo na fila: pendente",
      "Cálculo em processamento: pendente",
      "Cálculo pronto: pendente",
    ]);
    expect(screen.getByRole("status").textContent).toBe("");
  });

  it("marca e anuncia a etapa atual", () => {
    const { store } = renderizarComStore(<LinhaDoTempoDoCalculo />);

    act(() => {
      store.dispatch(calculoAceito(calculoAceitoDeExemplo));
    });

    const [, fila] = screen.getAllByRole("listitem");
    expect(fila.getAttribute("aria-current")).toBe("step");
    expect(screen.getByRole("status").textContent).toBe("Cálculo na fila");
  });

  it("anuncia quando o cálculo fica pronto", () => {
    const { store } = renderizarComStore(<LinhaDoTempoDoCalculo />);

    act(() => {
      store.dispatch(calculoAceito(calculoAceitoDeExemplo));
      store.dispatch(statusAtualizado(atualizacao("Completed", { soma: 9 })));
    });

    expect(screen.getByRole("status").textContent).toBe("Cálculo pronto");
    expect(textosDasEtapas().every((texto) => texto?.endsWith("concluída"))).toBe(true);
  });

  it("mostra a falha na última etapa", () => {
    const { store } = renderizarComStore(<LinhaDoTempoDoCalculo />);

    act(() => {
      store.dispatch(calculoAceito(calculoAceitoDeExemplo));
      store.dispatch(statusAtualizado(atualizacao("Failed", { motivo: "erro" })));
    });

    expect(textosDasEtapas().at(-1)).toBe("✕Cálculo falhou: com erro");
    expect(screen.getByRole("status").textContent).toBe("Cálculo falhou");
  });
});
