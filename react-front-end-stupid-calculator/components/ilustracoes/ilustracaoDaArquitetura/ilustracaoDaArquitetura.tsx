import {
  ALTURA_DA_PECA,
  ALTURA_DO_DIAGRAMA,
  CAMINHO_DA_CONEXAO,
  CAMINHO_DO_RETORNO,
  CENTRO_DO_DIAGRAMA,
  DESCRICAO_DA_ARQUITETURA,
  INDICE_DA_SETA_INVERTIDA,
  LARGURA_DA_PECA,
  LARGURA_DO_DIAGRAMA,
  ORIGEM_X_DA_PECA,
  PASSO_VERTICAL,
  PECAS_DA_ARQUITETURA,
  ROTULOS_DO_DIAGRAMA,
  X_DO_ROTULO_DA_CONEXAO,
  X_DO_ROTULO_DO_RETORNO,
  Y_DO_ROTULO_DA_CONEXAO,
  Y_DO_ROTULO_DO_RETORNO,
} from "@/constants/arquitetura";
import estilos from "./ilustracaoDaArquitetura.module.scss";

export default function IlustracaoDaArquitetura() {
  return (
    <div
      className={estilos.diagrama}
      role="img"
      aria-label={DESCRICAO_DA_ARQUITETURA}
    >
      <svg
        className={estilos.svg}
        viewBox={`0 0 ${LARGURA_DO_DIAGRAMA} ${ALTURA_DO_DIAGRAMA}`}
        aria-hidden="true"
        focusable="false"
      >
        {PECAS_DA_ARQUITETURA.map((linhas, indice) => {
          const y = indice * PASSO_VERTICAL;
          return (
            <g key={linhas.join(" ")}>
              <rect
                className={estilos.peca}
                x={ORIGEM_X_DA_PECA}
                y={y + 2}
                width={LARGURA_DA_PECA}
                height={ALTURA_DA_PECA}
                rx="8"
              />
              {linhas.map((linha, posicao) => (
                <text
                  key={linha}
                  className={estilos.texto}
                  x={CENTRO_DO_DIAGRAMA}
                  y={y + 2 + 28 - (linhas.length - 1) * 8 + posicao * 16}
                  textAnchor="middle"
                >
                  {linha}
                </text>
              ))}
              {indice < PECAS_DA_ARQUITETURA.length - 1 && (
                <path
                  className={estilos.seta}
                  d={
                    indice === INDICE_DA_SETA_INVERTIDA
                      ? `M${CENTRO_DO_DIAGRAMA} ${y + 74} V${y + 54} M${CENTRO_DO_DIAGRAMA - 6} ${y + 60} L${CENTRO_DO_DIAGRAMA} ${y + 54} L${CENTRO_DO_DIAGRAMA + 6} ${y + 60}`
                      : `M${CENTRO_DO_DIAGRAMA} ${y + 54} V${y + 74} M${CENTRO_DO_DIAGRAMA - 6} ${y + 68} L${CENTRO_DO_DIAGRAMA} ${y + 74} L${CENTRO_DO_DIAGRAMA + 6} ${y + 68}`
                  }
                />
              )}
            </g>
          );
        })}
        <path className={estilos.seta} d={CAMINHO_DO_RETORNO} />
        <path className={estilos.conexao} d={CAMINHO_DA_CONEXAO} />
        <text
          className={estilos.rotulo}
          x={X_DO_ROTULO_DO_RETORNO}
          y={Y_DO_ROTULO_DO_RETORNO}
          textAnchor="end"
          dominantBaseline="middle"
        >
          {ROTULOS_DO_DIAGRAMA.retorno}
        </text>
        <text
          className={estilos.rotulo}
          x={X_DO_ROTULO_DA_CONEXAO}
          y={Y_DO_ROTULO_DA_CONEXAO}
          textAnchor="start"
          dominantBaseline="middle"
        >
          {ROTULOS_DO_DIAGRAMA.conexao}
        </text>
      </svg>
    </div>
  );
}
