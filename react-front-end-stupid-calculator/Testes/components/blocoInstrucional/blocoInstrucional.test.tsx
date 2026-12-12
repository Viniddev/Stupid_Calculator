import { render, screen } from "@testing-library/react";
import { describe, expect, it } from "vitest";
import BlocoInstrucional from "@/components/blocoInstrucional/blocoInstrucional";

function renderizar(invertido?: boolean) {
  return render(
    <BlocoInstrucional
      titulo="Título do bloco"
      texto="Texto do bloco"
      descricaoDaIlustracao="Descrição da figura"
      invertido={invertido}
    >
      <span>conteudo da figura</span>
    </BlocoInstrucional>,
  );
}

describe("BlocoInstrucional", () => {
  it("mostra título em h4, texto e a figura com nome acessível contendo os children", () => {
    renderizar();

    expect(screen.getByRole("heading", { level: 4, name: "Título do bloco" })).toBeTruthy();
    expect(screen.getByText("Texto do bloco")).toBeTruthy();
    const figura = screen.getByRole("figure", { name: "Descrição da figura" });
    expect(figura.textContent).toBe("conteudo da figura");
  });

  it("não adiciona a classe invertido por padrão", () => {
    renderizar();

    expect(screen.getByRole("article").className).not.toContain("invertido");
  });

  it("adiciona a classe invertido quando a prop é verdadeira", () => {
    renderizar(true);

    expect(screen.getByRole("article").className).toContain("invertido");
  });
});
