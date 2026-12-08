import type { IRespostaDaApi } from "@/@types/IApi";

export type StatusDoCalculo =
  | "Requested"
  | "Queued"
  | "Processing"
  | "Completed"
  | "Failed";

export interface IParcelas {
  primeiraParcela: number;
  segundaParcela: number;
}

export interface ICalculoAceito {
  calculoId: string;
  status: "Queued";
  solicitadoEm: string;
  enfileiradoEm: string;
}

export interface IAtualizacaoDeStatus {
  calculoId: string;
  status: StatusDoCalculo;
  ocorridoEm: string;
  soma: number | null;
  motivo: string | null;
}

export interface IServicoDeCalculo {
  solicitar(parcelas: IParcelas): Promise<IRespostaDaApi<ICalculoAceito>>;
  acompanhar(
    calculoId: string,
    aoAtualizar: (atualizacao: IAtualizacaoDeStatus) => void,
  ): () => void;
}

export interface IEstadoDoCalculo {
  calculoId: string | null;
  status: StatusDoCalculo | null;
  soma: number | null;
  motivo: string | null;
  enviando: boolean;
  erroDeEnvio: string | null;
}

export type SituacaoDaEtapa = "pendente" | "atual" | "concluida" | "falhou";

export interface IEtapa {
  status: StatusDoCalculo;
  rotulo: string;
  situacao: SituacaoDaEtapa;
}

export interface IEtapaDaLinhaDoTempoProps {
  etapa: IEtapa;
}
