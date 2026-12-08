import type { IEtapa, SituacaoDaEtapa, StatusDoCalculo } from "@/@types/ICalculo";
import { ETAPAS, ORDEM_DOS_STATUS, ROTULO_DE_FALHA } from "@/constants/calculo";

function definirSituacao(
  posicao: number,
  status: StatusDoCalculo | null,
  enviando: boolean,
): SituacaoDaEtapa {
  if (status === null) {
    return enviando && posicao === 0 ? "atual" : "pendente";
  }

  if (status === "Completed") {
    return "concluida";
  }

  const posicaoAtual = ORDEM_DOS_STATUS[status];

  if (posicao < posicaoAtual) {
    return "concluida";
  }

  if (posicao > posicaoAtual) {
    return "pendente";
  }

  return status === "Failed" ? "falhou" : "atual";
}

export function montarEtapas(
  status: StatusDoCalculo | null,
  enviando: boolean,
): IEtapa[] {
  return ETAPAS.map((etapa, posicao) => {
    const situacao = definirSituacao(posicao, status, enviando);

    return {
      status: etapa.status,
      rotulo: situacao === "falhou" ? ROTULO_DE_FALHA : etapa.rotulo,
      situacao,
    };
  });
}
