import { act, fireEvent, render, screen, waitFor, within } from "@testing-library/react";
import { afterEach, describe, expect, it, vi } from "vitest";
import type { IAtualizacaoDeStatus } from "@/@types/ICalculo";
import { atualizacao, calculoAceitoDeExemplo } from "@/Testes/_mocks/calculo";
import Home from "@/app/page";
import { TEXTOS_INSTRUCIONAIS } from "@/constants/instrucional";
import { SETA_DE_ROLAGEM } from "@/constants/setaDeRolagem";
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

  it("monta a página na ordem formulário, seta, seção instrucional e rodapé", () => {
    render(
      <StoreProvider>
        <Home />
      </StoreProvider>,
    );

    const botao = screen.getByRole("button", { name: "Calcular" });
    const seta = screen.getByRole("link", { name: SETA_DE_ROLAGEM.rotulo });
    const secao = screen.getByRole("region", { name: TEXTOS_INSTRUCIONAIS.titulo });
    const rodape = screen.getByText(/@/);
    const vem = (anterior: Node, proximo: Node) =>
      Boolean(anterior.compareDocumentPosition(proximo) & Node.DOCUMENT_POSITION_FOLLOWING);
    expect(vem(botao, seta)).toBe(true);
    expect(vem(seta, secao)).toBe(true);
    expect(vem(secao, rodape)).toBe(true);
  });

  it("a seta aponta para o id da seção instrucional", () => {
    render(
      <StoreProvider>
        <Home />
      </StoreProvider>,
    );

    const seta = screen.getByRole("link", { name: SETA_DE_ROLAGEM.rotulo });
    const secao = screen.getByRole("region", { name: TEXTOS_INSTRUCIONAIS.titulo });
    expect(seta.getAttribute("href")).toBe(`#${secao.id}`);
  });

  it("tem um único h1 e a seção instrucional não adiciona região de status", () => {
    render(
      <StoreProvider>
        <Home />
      </StoreProvider>,
    );

    expect(screen.getAllByRole("heading", { level: 1 })).toHaveLength(1);
    const secao = screen.getByRole("region", { name: TEXTOS_INSTRUCIONAIS.titulo });
    expect(within(secao).queryAllByRole("status")).toHaveLength(0);
  });
});
