import { render, screen } from "@testing-library/react";
import { describe, expect, it } from "vitest";
import SetaDeRolagem from "@/components/setaDeRolagem/setaDeRolagem";
import { SETA_DE_ROLAGEM } from "@/constants/setaDeRolagem";

describe("SetaDeRolagem", () => {
  it("é um link com nome acessível apontando para a âncora da seção", () => {
    render(<SetaDeRolagem />);

    const link = screen.getByRole("link", { name: SETA_DE_ROLAGEM.rotulo });
    expect(link.getAttribute("href")).toBe("#como-funciona");
  });

  it("esconde o ícone dos leitores de tela", () => {
    const { container } = render(<SetaDeRolagem />);

    expect(container.querySelector("svg")?.getAttribute("aria-hidden")).toBe("true");
  });
});
