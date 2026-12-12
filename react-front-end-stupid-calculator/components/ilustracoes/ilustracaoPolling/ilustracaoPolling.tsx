import estilos from "./ilustracaoPolling.module.scss";

export default function IlustracaoPolling() {
  return (
    <svg
      className={estilos.ilustracao}
      viewBox="0 0 320 120"
      aria-hidden="true"
      focusable="false"
    >
      <rect
        className={estilos.peca}
        x="10"
        y="35"
        width="56"
        height="50"
        rx="8"
      />
      <text className={estilos.texto} x="38" y="65" textAnchor="middle">
        front
      </text>
      <rect
        className={estilos.peca}
        x="254"
        y="35"
        width="56"
        height="50"
        rx="8"
      />
      <text className={estilos.texto} x="282" y="65" textAnchor="middle">
        back
      </text>
      <g className={`${estilos.balao} ${estilos.primeiro}`}>
        <rect x="82" y="12" width="76" height="26" rx="8" />
        <text x="120" y="29" textAnchor="middle">
          já chegou?
        </text>
      </g>
      <g className={`${estilos.balao} ${estilos.segundo}`}>
        <rect x="104" y="47" width="76" height="26" rx="8" />
        <text x="142" y="64" textAnchor="middle">
          já chegou?
        </text>
      </g>
      <g className={`${estilos.balao} ${estilos.terceiro}`}>
        <rect x="126" y="82" width="76" height="26" rx="8" />
        <text x="164" y="99" textAnchor="middle">
          já chegou?
        </text>
      </g>
    </svg>
  );
}
