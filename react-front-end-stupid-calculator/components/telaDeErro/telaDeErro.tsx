"use client";

import type { ITelaDeErroProps } from "@/@types/ITelas";
import CodigoDeReferencia from "@/components/codigoDeReferencia/codigoDeReferencia";
import TelaDeStatus from "@/components/telaDeStatus/telaDeStatus";
import Button from "@/components/ui/button/button";

export default function TelaDeErro({ textos, error, retry }: ITelaDeErroProps) {
  return (
    <TelaDeStatus
      codigo={textos.codigo}
      titulo={textos.titulo}
      mensagem={textos.mensagem}
    >
      <Button type="button" onClick={() => retry()}>
        {textos.acao}
      </Button>
      <CodigoDeReferencia error={error} />
    </TelaDeStatus>
  );
}
