import { fireEvent, render, screen } from "@testing-library/react";
import { describe, expect, it, vi } from "vitest";
import ErroDaPagina from "@/app/error";
import { ROTULO_DO_CODIGO_DE_REFERENCIA, TELA_DE_ERRO } from "@/constants/telas";

const erroInterno = Object.assign(new Error("senha=123 em 10.0.0.1"), {
  digest: "abc123",
});

describe("ErroDaPagina", () => {
  it("tenta de novo ao clicar no botão", () => {
    const retry = vi.fn();
    render(<ErroDaPagina error={erroInterno} retry={retry} />);

    fireEvent.click(screen.getByRole("button", { name: TELA_DE_ERRO.acao }));

    expect(retry).toHaveBeenCalledOnce();
  });

  it("mostra só o código de referência, nunca a mensagem do erro", () => {
    const { container } = render(<ErroDaPagina error={erroInterno} retry={vi.fn()} />);

    expect(screen.getByText("abc123")).toBeTruthy();
    expect(container.textContent).not.toContain("senha=123");
  });

  it.each([new Error("sem digest"), "texto lançado", null])(
    "omite o código de referência quando o erro é %s",
    (erro) => {
      const { container } = render(<ErroDaPagina error={erro} retry={vi.fn()} />);

      expect(container.textContent).not.toContain(ROTULO_DO_CODIGO_DE_REFERENCIA);
    },
  );
});
