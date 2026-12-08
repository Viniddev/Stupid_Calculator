import type { IServicoDeCalculo } from "@/@types/ICalculo";
import { ATRASO_SIMULADO_EM_MS } from "@/constants/calculo";
import { criarCalculoSimulado } from "@/services/calculoSimulado";

export const servicoDeCalculo: IServicoDeCalculo =
  criarCalculoSimulado(ATRASO_SIMULADO_EM_MS);
