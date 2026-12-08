import { act, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { beforeEach, describe, expect, it, vi } from "vitest";
import type { IAtualizacaoDeStatus } from "@/@types/ICalculo";
import FormularioDeCalculo from "@/components/formularioDeCalculo/formularioDeCalculo";
import { MENSAGENS } from "@/constants/calculo";
import { servicoDeCalculo } from "@/services/servicoDeCalculo";
import { atualizacao, calculoAceitoDeExemplo, CALCULO_ID } from "../../_mocks/calculo";
import { renderizarComStore } from "../../_setup/renderizarComStore";

vi.mock("@/services/servicoDeCalculo", () => ({
  servicoDeCalculo: { solicitar: vi.fn(), acompanhar: vi.fn() },
}));

const solicitar = vi.mocked(servicoDeCalculo.solicitar);
const acompanhar = vi.mocked(servicoDeCalculo.acompanhar);
const cancelar = vi.fn();
let publicar: (evento: IAtualizacaoDeStatus) => void;

async function preencherEEnviar(primeira: string, segunda: string) {
  const usuario = userEvent.setup();

  if (primeira) {
    await usuario.type(screen.getByLabelText("Primeira parcela"), primeira);
  }

  if (segunda) {
    await usuario.type(screen.getByLabelText("Segunda parcela"), segunda);
  }

  await usuario.click(screen.getByRole("button", { name: "Calcular" }));

  return usuario;
}

describe("FormularioDeCalculo", () => {
  beforeEach(() => {
    solicitar.mockResolvedValue({ success: true, data: calculoAceitoDeExemplo });
    acompanhar.mockImplementation((_, aoAtualizar) => {
      publicar = aoAtualizar;
      return cancelar;
    });
  });

  it("mostra x antes de calcular", () => {
    renderizarComStore(<FormularioDeCalculo />);

    expect(screen.getByLabelText("Soma").textContent).toBe("x");
  });

  it("exige os dois números e não envia", async () => {
    renderizarComStore(<FormularioDeCalculo />);

    await preencherEEnviar("", "");

    expect(screen.getAllByText(MENSAGENS.parcelaObrigatoria)).toHaveLength(2);
    expect(solicitar).not.toHaveBeenCalled();
  });

  it("marca como inválido só o campo com erro", async () => {
    renderizarComStore(<FormularioDeCalculo />);

    await preencherEEnviar("6", "1.5");

    expect(screen.getByLabelText("Primeira parcela").getAttribute("aria-invalid")).toBe("false");
    expect(screen.getByLabelText("Segunda parcela").getAttribute("aria-invalid")).toBe("true");
    expect(screen.getByText(MENSAGENS.parcelaNaoInteira)).toBeTruthy();
    expect(solicitar).not.toHaveBeenCalled();
  });

  it("envia os inteiros, trava o formulário e mostra a soma ao concluir", async () => {
    renderizarComStore(<FormularioDeCalculo />);

    await preencherEEnviar("6", "-3");

    expect(solicitar).toHaveBeenCalledWith({ primeiraParcela: 6, segundaParcela: -3 });
    expect(acompanhar).toHaveBeenCalledWith(CALCULO_ID, expect.any(Function));
    const botao = screen.getByRole<HTMLButtonElement>("button", { name: "Calculando…" });
    expect(botao.disabled).toBe(true);
    expect(screen.getByLabelText<HTMLInputElement>("Primeira parcela").disabled).toBe(true);

    act(() => publicar(atualizacao("Completed", { soma: 3 })));

    expect(screen.getByLabelText("Soma").textContent).toBe("3");
    expect(screen.getByRole<HTMLButtonElement>("button", { name: "Calcular" }).disabled).toBe(
      false,
    );
  });

  it("volta para x e cancela o acompanhamento ao editar um número", async () => {
    renderizarComStore(<FormularioDeCalculo />);
    const usuario = await preencherEEnviar("6", "3");
    act(() => publicar(atualizacao("Completed", { soma: 9 })));

    await usuario.type(screen.getByLabelText("Primeira parcela"), "1");

    expect(screen.getByLabelText("Soma").textContent).toBe("x");
    expect(cancelar).toHaveBeenCalled();
  });

  it("avisa quando o envio falha, sem expor o erro interno", async () => {
    solicitar.mockRejectedValue(new Error("ECONNREFUSED 10.0.0.1"));
    renderizarComStore(<FormularioDeCalculo />);

    await preencherEEnviar("6", "3");

    expect(screen.getByRole("alert").textContent).toBe(MENSAGENS.falhaNoEnvio);
    expect(acompanhar).not.toHaveBeenCalled();
  });

  it.each([
    ["Muitas requisições.", "Muitas requisições."],
    ["", MENSAGENS.falhaNoEnvio],
  ])('avisa quando a API recusa o pedido com a mensagem "%s"', async (message, esperado) => {
    solicitar.mockResolvedValue({ success: false, message });
    renderizarComStore(<FormularioDeCalculo />);

    await preencherEEnviar("6", "3");

    expect(screen.getByRole("alert").textContent).toBe(esperado);
    expect(screen.getByRole<HTMLButtonElement>("button", { name: "Calcular" }).disabled).toBe(
      false,
    );
    expect(acompanhar).not.toHaveBeenCalled();
  });

  it("mostra o motivo quando o cálculo falha", async () => {
    renderizarComStore(<FormularioDeCalculo />);
    await preencherEEnviar("6", "3");

    act(() => publicar(atualizacao("Failed", { motivo: MENSAGENS.somaForaDoLimite })));

    expect(screen.getByRole("alert").textContent).toBe(MENSAGENS.somaForaDoLimite);
    expect(screen.getByLabelText("Soma").textContent).toBe("x");
  });
});
