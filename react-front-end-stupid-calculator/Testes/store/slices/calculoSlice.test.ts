import { describe, expect, it } from "vitest";
import {
  calculoAceito,
  calculoReiniciado,
  envioFalhou,
  envioIniciado,
  selecionarEmAndamento,
  selecionarMensagemDeErro,
  selecionarSoma,
  selecionarStatus,
  statusAtualizado,
} from "@/store/slices/calculoSlice";
import { criarStore } from "@/store/store";
import { atualizacao, calculoAceitoDeExemplo } from "../../_mocks/calculo";

function storeAcompanhando() {
  const store = criarStore();
  store.dispatch(envioIniciado());
  store.dispatch(calculoAceito(calculoAceitoDeExemplo));

  return store;
}

describe("calculoSlice", () => {
  it("fica em andamento do envio até o encerramento", () => {
    const store = criarStore();
    expect(selecionarEmAndamento(store.getState())).toBe(false);

    store.dispatch(envioIniciado());
    expect(selecionarEmAndamento(store.getState())).toBe(true);

    store.dispatch(calculoAceito(calculoAceitoDeExemplo));
    expect(selecionarEmAndamento(store.getState())).toBe(true);

    store.dispatch(statusAtualizado(atualizacao("Completed", { soma: 9 })));
    expect(selecionarEmAndamento(store.getState())).toBe(false);
    expect(selecionarSoma(store.getState())).toBe(9);
  });

  it("não regride quando o histórico chega atrasado", () => {
    const store = storeAcompanhando();
    store.dispatch(statusAtualizado(atualizacao("Processing")));

    store.dispatch(statusAtualizado(atualizacao("Requested")));
    store.dispatch(statusAtualizado(atualizacao("Queued")));

    expect(selecionarStatus(store.getState())).toBe("Processing");
  });

  it("ignora status repetido", () => {
    const store = storeAcompanhando();
    store.dispatch(statusAtualizado(atualizacao("Completed", { soma: 9 })));

    store.dispatch(statusAtualizado(atualizacao("Completed", { soma: 100 })));

    expect(selecionarSoma(store.getState())).toBe(9);
  });

  it("não troca um estado final por outro", () => {
    const store = storeAcompanhando();
    store.dispatch(statusAtualizado(atualizacao("Completed", { soma: 9 })));

    store.dispatch(statusAtualizado(atualizacao("Failed", { motivo: "erro" })));

    expect(selecionarStatus(store.getState())).toBe("Completed");
    expect(selecionarMensagemDeErro(store.getState())).toBeNull();
  });

  it("ignora atualização de outro cálculo", () => {
    const store = storeAcompanhando();

    store.dispatch(
      statusAtualizado(atualizacao("Completed", { calculoId: "outro", soma: 1 })),
    );

    expect(selecionarStatus(store.getState())).toBe("Queued");
    expect(selecionarSoma(store.getState())).toBeNull();
  });

  it("expõe o motivo quando o cálculo falha", () => {
    const store = storeAcompanhando();

    store.dispatch(statusAtualizado(atualizacao("Failed", { motivo: "estourou" })));

    expect(selecionarMensagemDeErro(store.getState())).toBe("estourou");
    expect(selecionarEmAndamento(store.getState())).toBe(false);
  });

  it("guarda a mensagem quando o envio falha e libera o formulário", () => {
    const store = criarStore();
    store.dispatch(envioIniciado());

    store.dispatch(envioFalhou("sem conexão"));

    expect(selecionarMensagemDeErro(store.getState())).toBe("sem conexão");
    expect(selecionarEmAndamento(store.getState())).toBe(false);
  });

  it("volta ao início ao reiniciar", () => {
    const store = storeAcompanhando();
    store.dispatch(statusAtualizado(atualizacao("Completed", { soma: 9 })));

    store.dispatch(calculoReiniciado());

    expect(selecionarStatus(store.getState())).toBeNull();
    expect(selecionarSoma(store.getState())).toBeNull();
  });
});
