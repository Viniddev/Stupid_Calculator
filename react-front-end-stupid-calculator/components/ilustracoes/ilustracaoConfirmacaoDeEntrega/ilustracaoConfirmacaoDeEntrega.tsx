import estilos from "./ilustracaoConfirmacaoDeEntrega.module.scss";

export default function IlustracaoConfirmacaoDeEntrega() {
  return (
    <svg
      className={estilos.ilustracao}
      viewBox="0 0 320 120"
      aria-hidden="true"
      focusable="false"
    >
      <g className={estilos.envelope}>
        <rect x="40" y="40" width="70" height="46" rx="6" />
        <path d="M40 46 L75 68 L110 46" />
      </g>
      <path className={estilos.seta} d="M124 63 H176 M168 55 L176 63 L168 71" />
      <rect
        className={estilos.entregue}
        x="190"
        y="40"
        width="70"
        height="46"
        rx="6"
      />
      <text className={estilos.texto} x="225" y="68" textAnchor="middle">
        feito
      </text>
      <g className={estilos.visto}>
        <circle cx="262" cy="38" r="16" />
        <path d="M254 38 L260 44 L271 32" />
      </g>
      <text className={estilos.ack} x="262" y="106" textAnchor="middle">
        ack
      </text>
    </svg>
  );
}
