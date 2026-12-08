"use client";

import type { IErroDeRotaProps } from "@/@types/ITelas";
import TelaDeErro from "@/components/telaDeErro/telaDeErro";
import { TELA_DE_ERRO_GLOBAL } from "@/constants/telas";
import "./globals.scss";

export default function ErroGlobal({ error, retry }: IErroDeRotaProps) {
  return (
    <html lang="pt-BR">
      <body>
        <title>{TELA_DE_ERRO_GLOBAL.titulo}</title>
        <TelaDeErro textos={TELA_DE_ERRO_GLOBAL} error={error} retry={retry} />
      </body>
    </html>
  );
}
