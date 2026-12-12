import { render, screen, within } from "@testing-library/react";
import { describe, expect, it } from "vitest";
import SecaoComoFunciona from "@/components/secaoComoFunciona/secaoComoFunciona";
import { TEXTOS_INSTRUCIONAIS, TOPICOS_INSTRUCIONAIS } from "@/constants/instrucional";

function renderizar() {
  render(<SecaoComoFunciona />);
  return screen.getByRole("region", { name: TEXTOS_INSTRUCIONAIS.titulo });
}

describe("SecaoComoFunciona", () => {
  it("é uma região nomeada pelo h2 e ancorada em #como-funciona", () => {
    const secao = renderizar();

    expect(secao.id).toBe("como-funciona");
    expect(within(secao).getByRole("heading", { level: 2, name: TEXTOS_INSTRUCIONAIS.titulo })).toBeTruthy();
  });

  it("tem 1 h2, 3 h3 e 5 h4, sem pular nível", () => {
    const secao = renderizar();
    const niveis = within(secao)
      .getAllByRole("heading")
      .map((titulo) => Number(titulo.tagName[1]));

    expect(niveis.filter((nivel) => nivel === 2)).toHaveLength(1);
    expect(niveis.filter((nivel) => nivel === 3)).toHaveLength(3);
    expect(niveis.filter((nivel) => nivel === 4)).toHaveLength(5);
    niveis.forEach((nivel, posicao) => {
      if (posicao > 0) expect(nivel - niveis[posicao - 1]).toBeLessThanOrEqual(1);
    });
  });

  it("mostra os tópicos na ordem", () => {
    const secao = renderizar();

    const topicos = within(secao).getAllByRole("heading", { level: 3 }).map((item) => item.textContent);
    expect(topicos).toEqual(TOPICOS_INSTRUCIONAIS.map((topico) => topico.titulo));
  });

  it("distribui os blocos 2, 2 e 1 entre os tópicos", () => {
    const secao = renderizar();

    const quantidades = within(secao)
      .getAllByRole("heading", { level: 3 })
      .map((titulo) => within(titulo.parentElement!.parentElement!).getAllByRole("article").length);
    expect(quantidades).toEqual([2, 2, 1]);
  });

  it("renderiza 5 artigos, cada um com uma figura nomeada", () => {
    const secao = renderizar();

    expect(within(secao).getAllByRole("article")).toHaveLength(5);
    expect(within(secao).getAllByRole("figure")).toHaveLength(5);
  });

  it("alterna o zigue-zague: só os blocos de posição ímpar são invertidos", () => {
    const secao = renderizar();

    const invertidos = within(secao)
      .getAllByRole("article")
      .map((artigo) => artigo.className.includes("invertido"));
    expect(invertidos).toEqual([false, true, false, true, false]);
  });

  it("termina com o parágrafo de fecho", () => {
    const secao = renderizar();

    expect(within(secao).getByText(TEXTOS_INSTRUCIONAIS.fecho)).toBeTruthy();
  });

  it("não cria nenhum role status", () => {
    const secao = renderizar();

    expect(within(secao).queryAllByRole("status")).toHaveLength(0);
  });
});
