import type {
  IBlocoInstrucional,
  IGrupoDeTopico,
  ITopicoInstrucional,
} from "@/@types/IInstrucional";

export function agruparBlocosPorTopico(
  topicos: ReadonlyArray<ITopicoInstrucional>,
  blocos: ReadonlyArray<IBlocoInstrucional>,
): IGrupoDeTopico[] {
  return topicos.map((topico) => ({
    topico,
    blocos: blocos
      .map((bloco, posicao) => ({ ...bloco, invertido: posicao % 2 === 1 }))
      .filter((bloco) => bloco.topico === topico.chave),
  }));
}
