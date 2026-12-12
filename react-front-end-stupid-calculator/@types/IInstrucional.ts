import type { ReactNode } from "react";

export type ChaveDaIlustracao =
  | "filaDeMensagens"
  | "confirmacaoDeEntrega"
  | "polling"
  | "conexaoAberta"
  | "arquitetura";

export type ChaveDoTopico = "filas" | "websocket" | "estrutura";

export interface IBlocoInstrucional {
  id: string;
  topico: ChaveDoTopico;
  titulo: string;
  texto: string;
  ilustracao: ChaveDaIlustracao;
  descricaoDaIlustracao: string;
}

export interface ITopicoInstrucional {
  chave: ChaveDoTopico;
  titulo: string;
  descricao: string;
}

export interface IBlocoPosicionado extends IBlocoInstrucional {
  invertido: boolean;
}

export interface IGrupoDeTopico {
  topico: ITopicoInstrucional;
  blocos: IBlocoPosicionado[];
}

export interface IBlocoInstrucionalProps {
  titulo: string;
  texto: string;
  descricaoDaIlustracao: string;
  invertido?: boolean;
  children: ReactNode;
}
