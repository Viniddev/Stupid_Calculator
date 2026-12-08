"use client";

import EtapaDaLinhaDoTempo from "@/components/etapaDaLinhaDoTempo/etapaDaLinhaDoTempo";
import { TEXTOS } from "@/constants/calculo";
import { useLinhaDoTempo } from "@/hooks/calculo/useLinhaDoTempo";
import estilos from "./linhaDoTempoDoCalculo.module.scss";

export default function LinhaDoTempoDoCalculo() {
  const { etapas, anuncio } = useLinhaDoTempo();

  return (
    <section aria-label={TEXTOS.andamento}>
      <ol className={estilos.linha}>
        {etapas.map((etapa) => (
          <EtapaDaLinhaDoTempo key={etapa.status} etapa={etapa} />
        ))}
      </ol>
      <p role="status" className="apenasLeitorDeTela">
        {anuncio}
      </p>
    </section>
  );
}
