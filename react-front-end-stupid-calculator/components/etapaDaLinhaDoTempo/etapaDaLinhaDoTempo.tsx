import type { IEtapaDaLinhaDoTempoProps } from "@/@types/ICalculo";
import { SIMBOLOS_DA_ETAPA, SITUACOES_DA_ETAPA } from "@/constants/calculo";
import estilos from "./etapaDaLinhaDoTempo.module.scss";

export default function EtapaDaLinhaDoTempo({ etapa }: IEtapaDaLinhaDoTempoProps) {
  const { rotulo, situacao } = etapa;

  return (
    <li
      className={`${estilos.etapa} ${estilos[situacao]}`}
      aria-current={situacao === "atual" ? "step" : undefined}
    >
      <span className={estilos.circulo} aria-hidden="true">
        {SIMBOLOS_DA_ETAPA[situacao]}
      </span>
      <span className={estilos.rotulo}>{rotulo}</span>
      <span className="apenasLeitorDeTela">: {SITUACOES_DA_ETAPA[situacao]}</span>
    </li>
  );
}
