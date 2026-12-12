import estilos from "./ilustracaoFilaDeMensagens.module.scss";

export default function IlustracaoFilaDeMensagens() {
  return (
    <svg
      className={estilos.ilustracao}
      viewBox="0 0 320 120"
      aria-hidden="true"
      focusable="false"
    >
      <rect
        className={estilos.fila}
        x="10"
        y="40"
        width="190"
        height="40"
        rx="8"
      />
      <g className={`${estilos.envelope} ${estilos.primeiro}`}>
        <rect x="20" y="50" width="30" height="20" rx="3" />
        <path d="M20 53 L35 63 L50 53" />
      </g>
      <g className={`${estilos.envelope} ${estilos.segundo}`}>
        <rect x="20" y="50" width="30" height="20" rx="3" />
        <path d="M20 53 L35 63 L50 53" />
      </g>
      <g className={`${estilos.envelope} ${estilos.terceiro}`}>
        <rect x="20" y="50" width="30" height="20" rx="3" />
        <path d="M20 53 L35 63 L50 53" />
      </g>
      <path className={estilos.seta} d="M206 60 H236 M228 52 L236 60 L228 68" />
      <rect
        className={estilos.processador}
        x="244"
        y="30"
        width="66"
        height="60"
        rx="10"
      />
      <text className={estilos.texto} x="277" y="64" textAnchor="middle">
        quem faz
      </text>
      <text className={estilos.legenda} x="105" y="102" textAnchor="middle">
        fila
      </text>
    </svg>
  );
}
