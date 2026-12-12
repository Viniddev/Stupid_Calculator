import { render, screen } from "@testing-library/react";
import { describe, expect, it } from "vitest";
import IlustracaoConexaoAberta from "@/components/ilustracoes/ilustracaoConexaoAberta/ilustracaoConexaoAberta";
import IlustracaoConfirmacaoDeEntrega from "@/components/ilustracoes/ilustracaoConfirmacaoDeEntrega/ilustracaoConfirmacaoDeEntrega";
import IlustracaoDaArquitetura from "@/components/ilustracoes/ilustracaoDaArquitetura/ilustracaoDaArquitetura";
import IlustracaoFilaDeMensagens from "@/components/ilustracoes/ilustracaoFilaDeMensagens/ilustracaoFilaDeMensagens";
import IlustracaoPolling from "@/components/ilustracoes/ilustracaoPolling/ilustracaoPolling";
import {
  DESCRICAO_DA_ARQUITETURA,
  PECAS_DA_ARQUITETURA,
  ROTULOS_DO_DIAGRAMA,
} from "@/constants/arquitetura";

describe("ilustrações decorativas", () => {
  it.each([
    ["filaDeMensagens", IlustracaoFilaDeMensagens],
    ["confirmacaoDeEntrega", IlustracaoConfirmacaoDeEntrega],
    ["polling", IlustracaoPolling],
    ["conexaoAberta", IlustracaoConexaoAberta],
  ])("%s renderiza um svg escondido dos leitores de tela", (_nome, Ilustracao) => {
    const { container } = render(<Ilustracao />);

    const svg = container.querySelector("svg");
    expect(svg?.getAttribute("aria-hidden")).toBe("true");
    expect(svg?.getAttribute("focusable")).toBe("false");
    expect(svg?.getAttribute("role")).toBeNull();
  });
});

describe("IlustracaoDaArquitetura", () => {
  it("expõe uma imagem com a descrição da arquitetura", () => {
    render(<IlustracaoDaArquitetura />);

    expect(screen.getByRole("img", { name: DESCRICAO_DA_ARQUITETURA })).toBeTruthy();
  });

  it("tem um único svg escondido dos leitores de tela", () => {
    const { container } = render(<IlustracaoDaArquitetura />);

    const svgs = container.querySelectorAll("svg");
    expect(svgs).toHaveLength(1);
    expect(svgs[0].getAttribute("aria-hidden")).toBe("true");
    expect(svgs[0].getAttribute("focusable")).toBe("false");
  });

  it("desenha as cinco peças, com um único Front", () => {
    const { container } = render(<IlustracaoDaArquitetura />);

    expect(container.querySelectorAll("svg rect")).toHaveLength(5);
    const texto = container.textContent ?? "";
    ["enfileiramento", "RabbitMQ", "notificação", "SignalR"].forEach((peca) =>
      expect(texto).toContain(peca),
    );
    expect(texto.match(/Front/g)).toHaveLength(1);
  });

  it("aponta a seta de baixo para cima só entre o RabbitMQ e a API de notificação", () => {
    const { container } = render(<IlustracaoDaArquitetura />);

    const caminhos = Array.from(container.querySelectorAll("svg path")).map((caminho) => {
      const [, inicio, fim] = /^M\S+ (\d+) V(\d+)/.exec(caminho.getAttribute("d") ?? "") ?? [];
      return Number(inicio) < Number(fim) ? "desce" : "sobe";
    });

    expect(caminhos.slice(0, PECAS_DA_ARQUITETURA.length - 1)).toEqual([
      "desce",
      "desce",
      "sobe",
      "desce",
    ]);
  });

  it("desenha o retorno dos avisos e a conexão com o hub, cada um com o seu rótulo", () => {
    const { container } = render(<IlustracaoDaArquitetura />);

    const texto = container.textContent ?? "";
    expect(texto).toContain(ROTULOS_DO_DIAGRAMA.retorno);
    expect(texto).toContain(ROTULOS_DO_DIAGRAMA.conexao);
    expect(container.querySelectorAll("svg path[d]").length).toBeGreaterThanOrEqual(
      PECAS_DA_ARQUITETURA.length - 1 + 2,
    );
  });
});
