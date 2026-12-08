import type { Metadata } from "next";
import { TEXTOS } from "@/constants/calculo";
import StoreProvider from "@/store/StoreProvider";
import "./globals.scss";

export const metadata: Metadata = {
  title: TEXTOS.titulo,
  description: TEXTOS.descricao,
};

export default function RootLayout({ children }: LayoutProps<"/">) {
  return (
    <html lang="pt-BR">
      <body>
        <StoreProvider>{children}</StoreProvider>
      </body>
    </html>
  );
}
