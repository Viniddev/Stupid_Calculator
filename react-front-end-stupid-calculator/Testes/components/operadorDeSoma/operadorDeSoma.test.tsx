import { render, screen } from "@testing-library/react";
import userEvent from "@testing-library/user-event";
import { describe, expect, it, vi } from "vitest";
import OperadorDeSoma from "@/components/operadorDeSoma/operadorDeSoma";

const AVISO_PREMIUM = "Mudar a operação é apenas para usuários premium.";

describe("OperadorDeSoma", () => {
  it("mostra o + como a operação atual, bloqueada", () => {
    render(<OperadorDeSoma />);

    const operador = screen.getByRole("button", { name: "Operação: soma" });

    expect(operador.getAttribute("aria-disabled")).toBe("true");
    expect(operador.textContent).toContain("+");
  });

  it("descreve que mudar a operação é só para usuários premium", () => {
    render(<OperadorDeSoma />);

    expect(
      screen.getByRole("button", { name: "Operação: soma", description: AVISO_PREMIUM }),
    ).toBeTruthy();
    expect(screen.getByRole("tooltip").textContent).toBe(AVISO_PREMIUM);
  });

  it("não envia o formulário quando clicado", async () => {
    const enviar = vi.fn((evento: { preventDefault: () => void }) => evento.preventDefault());
    render(
      <form onSubmit={enviar}>
        <OperadorDeSoma />
      </form>,
    );

    await userEvent.click(screen.getByRole("button", { name: "Operação: soma" }));

    expect(enviar).not.toHaveBeenCalled();
  });

  it("recebe foco pelo teclado para quem não usa mouse", async () => {
    render(<OperadorDeSoma />);

    await userEvent.tab();

    expect(document.activeElement).toBe(screen.getByRole("button", { name: "Operação: soma" }));
  });
});
