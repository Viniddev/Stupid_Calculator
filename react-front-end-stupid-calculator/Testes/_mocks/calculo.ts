import type {
  IAtualizacaoDeStatus,
  ICalculoAceito,
  StatusDoCalculo,
} from "@/@types/ICalculo";

export const CALCULO_ID = "3f0c2f9e-6b1a-4c53-9a53-2d0f4f9b7e11";

export const calculoAceitoDeExemplo: ICalculoAceito = {
  calculoId: CALCULO_ID,
  status: "Queued",
  solicitadoEm: "2026-12-07T12:00:00Z",
  enfileiradoEm: "2026-12-07T12:00:00.010Z",
};

export function atualizacao(
  status: StatusDoCalculo,
  dados: Partial<IAtualizacaoDeStatus> = {},
): IAtualizacaoDeStatus {
  return {
    calculoId: CALCULO_ID,
    status,
    ocorridoEm: "2026-12-07T12:00:00.100Z",
    soma: null,
    motivo: null,
    ...dados,
  };
}
