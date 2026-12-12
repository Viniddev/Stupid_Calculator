import estilos from "./ilustracaoConexaoAberta.module.scss";

export default function IlustracaoConexaoAberta() {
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
      <path className={estilos.canal} d="M72 60 H248" />
      <g className={estilos.mensagem}>
        <rect x="242" y="50" width="26" height="20" rx="3" />
        <path d="M242 53 L255 63 L268 53" />
      </g>
      <text className={estilos.legenda} x="160" y="96" textAnchor="middle">
        canal aberto
      </text>
    </svg>
  );
}
