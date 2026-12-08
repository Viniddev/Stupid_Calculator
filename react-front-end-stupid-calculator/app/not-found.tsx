import type { Metadata } from "next";
import LinkDeAcao from "@/components/linkDeAcao/linkDeAcao";
import TelaDeStatus from "@/components/telaDeStatus/telaDeStatus";
import { TEXTOS } from "@/constants/calculo";
import { TELA_NAO_ENCONTRADA } from "@/constants/telas";

export const metadata: Metadata = {
  title: `${TELA_NAO_ENCONTRADA.titulo} · ${TEXTOS.titulo}`,
};

export default function NotFound() {
  return (
    <TelaDeStatus
      codigo={TELA_NAO_ENCONTRADA.codigo}
      titulo={TELA_NAO_ENCONTRADA.titulo}
      mensagem={TELA_NAO_ENCONTRADA.mensagem}
    >
      <LinkDeAcao href="/">{TELA_NAO_ENCONTRADA.acao}</LinkDeAcao>
    </TelaDeStatus>
  );
}
