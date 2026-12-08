import { renderToStaticMarkup } from "react-dom/server";
import { describe, expect, it } from "vitest";
import RootLayout from "@/app/layout";

describe("RootLayout", () => {
  it("declara o documento em português e renderiza o conteúdo", () => {
    const html = renderToStaticMarkup(
      <RootLayout params={Promise.resolve({})}>
        <p>conteúdo</p>
      </RootLayout>,
    );

    expect(html).toContain('<html lang="pt-BR">');
    expect(html).toContain("<p>conteúdo</p>");
  });
});
