import { createSlice, type PayloadAction } from "@reduxjs/toolkit";
import type {
  IAtualizacaoDeStatus,
  ICalculoAceito,
  IEstadoDoCalculo,
  StatusDoCalculo,
} from "@/@types/ICalculo";
import { ORDEM_DOS_STATUS } from "@/constants/calculo";

const estadoInicial: IEstadoDoCalculo = {
  calculoId: null,
  status: null,
  soma: null,
  motivo: null,
  enviando: false,
  erroDeEnvio: null,
};

function avanca(atual: StatusDoCalculo | null, novo: StatusDoCalculo): boolean {
  return atual === null || ORDEM_DOS_STATUS[novo] > ORDEM_DOS_STATUS[atual];
}

function estaEncerrado(status: StatusDoCalculo): boolean {
  return status === "Completed" || status === "Failed";
}

export const calculoSlice = createSlice({
  name: "calculo",
  initialState: estadoInicial,
  reducers: {
    envioIniciado: () => ({ ...estadoInicial, enviando: true }),
    calculoAceito: (_, { payload }: PayloadAction<ICalculoAceito>) => ({
      ...estadoInicial,
      calculoId: payload.calculoId,
      status: payload.status,
    }),
    envioFalhou: (_, { payload }: PayloadAction<string>) => ({
      ...estadoInicial,
      erroDeEnvio: payload,
    }),
    statusAtualizado: (estado, { payload }: PayloadAction<IAtualizacaoDeStatus>) => {
      if (payload.calculoId !== estado.calculoId || !avanca(estado.status, payload.status)) {
        return;
      }

      estado.status = payload.status;
      estado.soma = payload.soma;
      estado.motivo = payload.motivo;
    },
    calculoReiniciado: () => estadoInicial,
  },
  selectors: {
    selecionarCalculoId: (estado) => estado.calculoId,
    selecionarStatus: (estado) => estado.status,
    selecionarSoma: (estado) => estado.soma,
    selecionarEnviando: (estado) => estado.enviando,
    selecionarMensagemDeErro: (estado) => estado.erroDeEnvio ?? estado.motivo,
    selecionarEmAndamento: (estado) =>
      estado.enviando || (estado.status !== null && !estaEncerrado(estado.status)),
  },
});

export const {
  envioIniciado,
  calculoAceito,
  envioFalhou,
  statusAtualizado,
  calculoReiniciado,
} = calculoSlice.actions;

export const {
  selecionarCalculoId,
  selecionarStatus,
  selecionarSoma,
  selecionarEnviando,
  selecionarMensagemDeErro,
  selecionarEmAndamento,
} = calculoSlice.selectors;
