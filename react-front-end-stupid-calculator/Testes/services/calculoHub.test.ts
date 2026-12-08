import { afterEach, beforeEach, describe, expect, it, vi } from "vitest";
import { CALCULO_ID, atualizacao } from "@/Testes/_mocks/calculo";
import {
  EVENTO_STATUS_ATUALIZADO,
  METODO_ENTRAR_NO_CALCULO,
  URL_DO_HUB_DE_CALCULOS,
} from "@/constants/calculo";

const conexao = vi.hoisted(() => ({
  on: vi.fn(),
  onreconnected: vi.fn(),
  start: vi.fn(),
  invoke: vi.fn(),
  stop: vi.fn(),
}));

const construtor = vi.hoisted(() => ({
  withUrl: vi.fn(),
  withAutomaticReconnect: vi.fn(),
  configureLogging: vi.fn(),
}));

vi.mock("@microsoft/signalr", () => ({
  HttpTransportType: { WebSockets: 1 },
  LogLevel: { Warning: 3 },
  HubConnectionBuilder: class {
    withUrl(...argumentos: unknown[]) {
      construtor.withUrl(...argumentos);
      return this;
    }
    withAutomaticReconnect() {
      construtor.withAutomaticReconnect();
      return this;
    }
    configureLogging(nivel: unknown) {
      construtor.configureLogging(nivel);
      return this;
    }
    build() {
      return conexao;
    }
  },
}));

const { acompanharCalculo } = await import("@/services/calculoHub");

function eventoRegistrado(): (dados: unknown) => void {
  return conexao.on.mock.calls.find(([nome]) => nome === EVENTO_STATUS_ATUALIZADO)![1];
}

describe("acompanharCalculo", () => {
  beforeEach(() => {
    conexao.start.mockResolvedValue(undefined);
    conexao.invoke.mockResolvedValue(undefined);
    conexao.stop.mockResolvedValue(undefined);
  });

  afterEach(() => {
    vi.clearAllMocks();
    vi.restoreAllMocks();
  });

  it("conecta só por websocket e sem credenciais no hub da API de notificação", () => {
    acompanharCalculo(CALCULO_ID, vi.fn());

    expect(construtor.withUrl).toHaveBeenCalledWith(URL_DO_HUB_DE_CALCULOS, {
      transport: 1,
      withCredentials: false,
    });
    expect(construtor.withAutomaticReconnect).toHaveBeenCalled();
  });

  it("entra no grupo do cálculo depois de conectar", async () => {
    acompanharCalculo(CALCULO_ID, vi.fn());

    await vi.waitFor(() =>
      expect(conexao.invoke).toHaveBeenCalledWith(METODO_ENTRAR_NO_CALCULO, CALCULO_ID),
    );
    expect(conexao.start.mock.invocationCallOrder[0]).toBeLessThan(
      conexao.invoke.mock.invocationCallOrder[0],
    );
  });

  it("repassa cada StatusAtualizado recebido", () => {
    const aoAtualizar = vi.fn();
    acompanharCalculo(CALCULO_ID, aoAtualizar);

    eventoRegistrado()(atualizacao("Completed", { soma: 9 }));

    expect(aoAtualizar).toHaveBeenCalledWith(atualizacao("Completed", { soma: 9 }));
  });

  it("não devolve valor ao servidor mesmo quando o callback devolve", () => {
    acompanharCalculo(CALCULO_ID, () => ({ type: "calculo/statusAtualizado" }) as never);

    const retorno = eventoRegistrado()(atualizacao("Processing"));

    expect(retorno).toBeUndefined();
  });

  it("entra no grupo de novo depois de reconectar", async () => {
    acompanharCalculo(CALCULO_ID, vi.fn());
    await vi.waitFor(() => expect(conexao.invoke).toHaveBeenCalledTimes(1));

    conexao.onreconnected.mock.calls[0][0]();

    expect(conexao.invoke).toHaveBeenCalledTimes(2);
    expect(conexao.invoke).toHaveBeenLastCalledWith(METODO_ENTRAR_NO_CALCULO, CALCULO_ID);
  });

  it("encerra a conexão quando o acompanhamento é cancelado", async () => {
    const cancelar = acompanharCalculo(CALCULO_ID, vi.fn());

    cancelar();

    await vi.waitFor(() => expect(conexao.stop).toHaveBeenCalled());
  });

  it("registra o erro sem entrar no grupo quando não consegue conectar", async () => {
    const erroNoConsole = vi.spyOn(console, "error").mockImplementation(() => {});
    conexao.start.mockRejectedValue(new Error("hub fora do ar"));

    acompanharCalculo(CALCULO_ID, vi.fn());

    await vi.waitFor(() => expect(erroNoConsole).toHaveBeenCalled());
    expect(conexao.invoke).not.toHaveBeenCalled();
  });

  it("registra o erro quando não consegue entrar de novo depois de reconectar", async () => {
    const erroNoConsole = vi.spyOn(console, "error").mockImplementation(() => {});
    acompanharCalculo(CALCULO_ID, vi.fn());
    await vi.waitFor(() => expect(conexao.invoke).toHaveBeenCalledTimes(1));
    conexao.invoke.mockRejectedValue(new Error("limite excedido"));

    conexao.onreconnected.mock.calls[0][0]();

    await vi.waitFor(() => expect(erroNoConsole).toHaveBeenCalled());
  });
});
