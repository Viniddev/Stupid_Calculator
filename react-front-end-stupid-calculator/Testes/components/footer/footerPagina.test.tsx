import { render, screen } from "@testing-library/react";
import { describe, expect, it } from "vitest";
import Footer from "@/components/footer/footerPagina";
import { TEXTOS_DO_RODAPE } from "@/constants/rodape";

describe("Footer", () => {
  it("renderiza o rodapé com a chamada para contato", () => {
    const { container } = render(<Footer />);

    expect(container.querySelector("footer")).not.toBeNull();
    expect(screen.getByText(TEXTOS_DO_RODAPE.chamada)).toBeTruthy();
  });

  it("mostra o e-mail como link mailto", () => {
    render(<Footer />);

    const link = screen.getByRole("link", { name: TEXTOS_DO_RODAPE.email });
    expect(link.getAttribute("href")).toBe(`mailto:${TEXTOS_DO_RODAPE.email}`);
  });

  it("não mostra telefone", () => {
    const { container } = render(<Footer />);

    expect(container.textContent).not.toMatch(/telefone|tel\.?:/i);
    expect(container.textContent).not.toMatch(/\d{4,}[-\s]?\d{4}/);
  });
});
