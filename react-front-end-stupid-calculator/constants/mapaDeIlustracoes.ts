import type { ComponentType } from "react";
import type { ChaveDaIlustracao } from "@/@types/IInstrucional";
import IlustracaoConexaoAberta from "@/components/ilustracoes/ilustracaoConexaoAberta/ilustracaoConexaoAberta";
import IlustracaoConfirmacaoDeEntrega from "@/components/ilustracoes/ilustracaoConfirmacaoDeEntrega/ilustracaoConfirmacaoDeEntrega";
import IlustracaoDaArquitetura from "@/components/ilustracoes/ilustracaoDaArquitetura/ilustracaoDaArquitetura";
import IlustracaoFilaDeMensagens from "@/components/ilustracoes/ilustracaoFilaDeMensagens/ilustracaoFilaDeMensagens";
import IlustracaoPolling from "@/components/ilustracoes/ilustracaoPolling/ilustracaoPolling";

export const ILUSTRACOES: Record<ChaveDaIlustracao, ComponentType> = {
  filaDeMensagens: IlustracaoFilaDeMensagens,
  confirmacaoDeEntrega: IlustracaoConfirmacaoDeEntrega,
  polling: IlustracaoPolling,
  conexaoAberta: IlustracaoConexaoAberta,
  arquitetura: IlustracaoDaArquitetura,
};
