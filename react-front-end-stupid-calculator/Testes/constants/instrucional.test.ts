import { describe, expect, it } from "vitest";
import { DESCRICAO_DA_ARQUITETURA } from "@/constants/arquitetura";
import {
  BLOCOS_INSTRUCIONAIS,
  TEXTOS_INSTRUCIONAIS,
  TOPICOS_INSTRUCIONAIS,
} from "@/constants/instrucional";
import { ILUSTRACOES } from "@/constants/mapaDeIlustracoes";
import { SETA_DE_ROLAGEM } from "@/constants/setaDeRolagem";

function todosOsTextos(): string[] {
  return [
    ...Object.values(TEXTOS_INSTRUCIONAIS),
    ...TOPICOS_INSTRUCIONAIS.flatMap((topico) => [topico.titulo, topico.descricao]),
    ...BLOCOS_INSTRUCIONAIS.flatMap((bloco) => [
      bloco.titulo,
      bloco.texto,
      bloco.descricaoDaIlustracao,
    ]),
    DESCRICAO_DA_ARQUITETURA,
    SETA_DE_ROLAGEM.rotulo,
  ];
}

describe("constantes instrucionais", () => {
  it("o mapa de ilustrações cobre toda ilustração usada nos blocos", () => {
    BLOCOS_INSTRUCIONAIS.forEach((bloco) => {
      expect(ILUSTRACOES[bloco.ilustracao]).toBeTypeOf("function");
    });
  });

  it("todo bloco aponta para um tópico existente", () => {
    const chaves = TOPICOS_INSTRUCIONAIS.map((topico) => topico.chave);

    BLOCOS_INSTRUCIONAIS.forEach((bloco) => expect(chaves).toContain(bloco.topico));
  });

  it("os ids dos blocos são únicos", () => {
    const ids = BLOCOS_INSTRUCIONAIS.map((bloco) => bloco.id);

    expect(new Set(ids).size).toBe(ids.length);
  });

  it("nenhum texto expõe porta, hostname, localhost ou URL", () => {
    todosOsTextos().forEach((texto) => {
      expect(texto).not.toMatch(/localhost|127\.0\.0\.1|https?:\/\/|www\./i);
      expect(texto).not.toMatch(/:\d{2,5}\b/);
      expect(texto).not.toMatch(/\b\d{4,5}\b/);
    });
  });
});
