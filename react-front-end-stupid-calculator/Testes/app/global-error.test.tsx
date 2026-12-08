import { renderToStaticMarkup } from "react-dom/server";
import { describe, expect, it, vi } from "vitest";
import ErroGlobal from "@/app/global-error";
import { TELA_DE_ERRO_GLOBAL } from "@/constants/telas";

describe("ErroGlobal", () => {
  it("renderiza o próprio documento em português, sem expor o erro", () => {
    const html = renderToStaticMarkup(
      <ErroGlobal error={new Error("connection string")} retry={vi.fn()} />,
    );

    expect(html).toContain('<html lang="pt-BR">');
    expect(html).toContain(`<title>${TELA_DE_ERRO_GLOBAL.titulo}</title>`);
    expect(html).toContain(TELA_DE_ERRO_GLOBAL.acao);
    expect(html).not.toContain("connection string");
  });
});
