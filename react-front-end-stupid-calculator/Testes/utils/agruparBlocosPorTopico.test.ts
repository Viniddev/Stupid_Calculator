import { describe, expect, it } from "vitest";
import type { IBlocoInstrucional, ITopicoInstrucional } from "@/@types/IInstrucional";
import { agruparBlocosPorTopico } from "@/utils/agruparBlocosPorTopico";

const topicos: ITopicoInstrucional[] = [
  { chave: "filas", titulo: "Filas", descricao: "d1" },
  { chave: "websocket", titulo: "Aviso", descricao: "d2" },
  { chave: "estrutura", titulo: "Estrutura", descricao: "d3" },
];

function bloco(id: string, topico: IBlocoInstrucional["topico"]): IBlocoInstrucional {
  return { id, topico, titulo: id, texto: id, ilustracao: "polling", descricaoDaIlustracao: id };
}

describe("agruparBlocosPorTopico", () => {
  it("preserva a ordem dos tópicos e agrupa os blocos de cada um", () => {
    const grupos = agruparBlocosPorTopico(topicos, [
      bloco("a", "filas"),
      bloco("b", "websocket"),
      bloco("c", "filas"),
    ]);

    expect(grupos.map((grupo) => grupo.topico.chave)).toEqual(["filas", "websocket", "estrutura"]);
    expect(grupos[0].blocos.map((item) => item.id)).toEqual(["a", "c"]);
    expect(grupos[1].blocos.map((item) => item.id)).toEqual(["b"]);
  });

  it("devolve o tópico sem blocos com lista vazia", () => {
    const grupos = agruparBlocosPorTopico(topicos, [bloco("a", "filas")]);

    expect(grupos[2].blocos).toEqual([]);
  });

  it("inverte pela posição global: ímpares invertidos e pares não", () => {
    const grupos = agruparBlocosPorTopico(topicos, [
      bloco("a", "filas"),
      bloco("b", "websocket"),
      bloco("c", "filas"),
      bloco("d", "estrutura"),
    ]);

    const porId = Object.fromEntries(
      grupos.flatMap((grupo) => grupo.blocos).map((item) => [item.id, item.invertido]),
    );
    expect(porId).toEqual({ a: false, b: true, c: false, d: true });
  });

  it("com um único bloco, ele não é invertido", () => {
    const grupos = agruparBlocosPorTopico(topicos, [bloco("a", "filas")]);

    expect(grupos[0].blocos[0].invertido).toBe(false);
  });

  it("sem blocos, todos os grupos ficam vazios", () => {
    const grupos = agruparBlocosPorTopico(topicos, []);

    expect(grupos).toHaveLength(3);
    expect(grupos.every((grupo) => grupo.blocos.length === 0)).toBe(true);
  });

  it("sem tópicos, devolve lista vazia", () => {
    expect(agruparBlocosPorTopico([], [bloco("a", "filas")])).toEqual([]);
  });
});
