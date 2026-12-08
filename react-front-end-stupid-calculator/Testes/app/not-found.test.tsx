import { render, screen } from "@testing-library/react";
import { describe, expect, it } from "vitest";
import NotFound from "@/app/not-found";
import { TELA_NAO_ENCONTRADA } from "@/constants/telas";

describe("NotFound", () => {
  it("explica o 404 e leva de volta para a calculadora", () => {
    render(<NotFound />);

    expect(screen.getByRole("heading", { level: 1 }).textContent).toBe(
      TELA_NAO_ENCONTRADA.titulo,
    );
    const link = screen.getByRole("link", { name: TELA_NAO_ENCONTRADA.acao });
    expect(link.getAttribute("href")).toBe("/");
  });
});
