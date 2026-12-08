"use client";

import type { IErroDeRotaProps } from "@/@types/ITelas";
import TelaDeErro from "@/components/telaDeErro/telaDeErro";
import { TELA_DE_ERRO } from "@/constants/telas";

export default function ErroDaPagina({ error, retry }: IErroDeRotaProps) {
  return <TelaDeErro textos={TELA_DE_ERRO} error={error} retry={retry} />;
}
