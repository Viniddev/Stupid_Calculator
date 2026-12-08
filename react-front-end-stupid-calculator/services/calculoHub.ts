import { HttpTransportType, HubConnectionBuilder, LogLevel } from "@microsoft/signalr";
import type { IAtualizacaoDeStatus } from "@/@types/ICalculo";
import {
  EVENTO_STATUS_ATUALIZADO,
  METODO_ENTRAR_NO_CALCULO,
  URL_DO_HUB_DE_CALCULOS,
} from "@/constants/calculo";

export function acompanharCalculo(
  calculoId: string,
  aoAtualizar: (atualizacao: IAtualizacaoDeStatus) => void,
): () => void {
  const conexao = new HubConnectionBuilder()
    .withUrl(URL_DO_HUB_DE_CALCULOS, {
      transport: HttpTransportType.WebSockets,
      withCredentials: false,
    })
    .withAutomaticReconnect()
    .configureLogging(LogLevel.Warning)
    .build();

  const entrar = () => conexao.invoke(METODO_ENTRAR_NO_CALCULO, calculoId);
  const avisarFalha = (erro: unknown) =>
    console.error("Não foi possível acompanhar o cálculo.", erro);

  // O handler não pode devolver valor: o cliente SignalR trataria o retorno como resposta ao servidor
  // (client results) e acusaria erro, já que StatusAtualizado é só um aviso.
  conexao.on(EVENTO_STATUS_ATUALIZADO, (atualizacao: IAtualizacaoDeStatus) => {
    aoAtualizar(atualizacao);
  });
  // A conexão nova não está mais no grupo: é preciso entrar de novo, e o hub reenvia o histórico.
  conexao.onreconnected(() => {
    entrar().catch(avisarFalha);
  });

  const iniciando = conexao.start().then(entrar).catch(avisarFalha);

  return () => {
    void iniciando.then(() => conexao.stop());
  };
}
