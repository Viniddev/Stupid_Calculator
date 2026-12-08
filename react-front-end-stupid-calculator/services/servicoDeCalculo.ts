import type { IServicoDeCalculo } from "@/@types/ICalculo";
import { agendarCalculo } from "@/services/calculoApi";
import { acompanharCalculo } from "@/services/calculoHub";

export const servicoDeCalculo: IServicoDeCalculo = {
  solicitar: agendarCalculo,
  acompanhar: acompanharCalculo,
};
