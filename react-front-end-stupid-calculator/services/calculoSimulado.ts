import type {
  IAtualizacaoDeStatus,
  IParcelas,
  IServicoDeCalculo,
} from "@/@types/ICalculo";
import { MENSAGENS } from "@/constants/calculo";
import { cabeEmInteiro } from "@/utils/parcelas";

function esperar(atrasoEmMs: number): Promise<void> {
  return new Promise((resolver) => setTimeout(resolver, atrasoEmMs));
}

function emProcessamento(calculoId: string): IAtualizacaoDeStatus {
  return {
    calculoId,
    status: "Processing",
    ocorridoEm: new Date().toISOString(),
    soma: null,
    motivo: null,
  };
}

function encerrar(calculoId: string, parcelas: IParcelas): IAtualizacaoDeStatus {
  const soma = parcelas.primeiraParcela + parcelas.segundaParcela;
  const cabe = cabeEmInteiro(soma);

  return {
    calculoId,
    status: cabe ? "Completed" : "Failed",
    ocorridoEm: new Date().toISOString(),
    soma: cabe ? soma : null,
    motivo: cabe ? null : MENSAGENS.somaForaDoLimite,
  };
}

// Imita o contrato das duas APIs enquanto elas não existem.
export function criarCalculoSimulado(atrasoEmMs: number): IServicoDeCalculo {
  let sequencia = 0;
  let ultimo: { calculoId: string; parcelas: IParcelas } | null = null;

  return {
    async solicitar(parcelas) {
      await esperar(atrasoEmMs);

      sequencia += 1;
      ultimo = { calculoId: `simulado-${sequencia}`, parcelas };
      const agora = new Date().toISOString();

      return {
        success: true,
        data: {
          calculoId: ultimo.calculoId,
          status: "Queued",
          solicitadoEm: agora,
          enfileiradoEm: agora,
        },
      };
    },

    acompanhar(calculoId, aoAtualizar) {
      if (ultimo?.calculoId !== calculoId) {
        return () => {};
      }

      const { parcelas } = ultimo;
      const temporizadores = [
        setTimeout(() => aoAtualizar(emProcessamento(calculoId)), atrasoEmMs),
        setTimeout(() => aoAtualizar(encerrar(calculoId, parcelas)), atrasoEmMs * 2),
      ];

      return () => temporizadores.forEach(clearTimeout);
    },
  };
}
