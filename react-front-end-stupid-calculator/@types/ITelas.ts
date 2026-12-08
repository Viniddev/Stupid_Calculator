import type { ReactNode } from "react";

export interface ITextosDaTela {
  codigo: string;
  titulo: string;
  mensagem: string;
  acao: string;
}

export interface ITelaDeStatusProps {
  codigo: string;
  titulo: string;
  mensagem: string;
  children: ReactNode;
}

export interface IErroDeRotaProps {
  error: unknown;
  retry: () => void;
}

export interface ITelaDeErroProps extends IErroDeRotaProps {
  textos: ITextosDaTela;
}

export interface ICodigoDeReferenciaProps {
  error: unknown;
}
