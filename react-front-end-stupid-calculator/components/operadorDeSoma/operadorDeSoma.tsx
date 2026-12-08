import { useId } from "react";
import { TEXTOS } from "@/constants/calculo";
import estilos from "./operadorDeSoma.module.scss";

export default function OperadorDeSoma() {
  const idDoAviso = useId();

  return (
    <button
      type="button"
      className={estilos.operador}
      aria-label={TEXTOS.operacaoAtual}
      aria-describedby={idDoAviso}
      aria-disabled="true"
    >
      <span aria-hidden="true">+</span>
      <span id={idDoAviso} role="tooltip" className={estilos.aviso}>
        {TEXTOS.operacaoPremium}
      </span>
    </button>
  );
}
