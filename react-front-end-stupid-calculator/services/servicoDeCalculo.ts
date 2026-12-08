import type { IServicoDeCalculo } from "@/@types/ICalculo";
import { agendarCalculo } from "@/services/calculoApi";

export const servicoDeCalculo: IServicoDeCalculo = {
  solicitar: agendarCalculo,
  // Sem a API de notificação ainda não há hub: o acompanhamento entra com ela, em calculoHub.ts.
  acompanhar: () => () => {},
};
