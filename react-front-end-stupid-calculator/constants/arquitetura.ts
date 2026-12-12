export const DESCRICAO_DA_ARQUITETURA =
  "Diagrama do fluxo de um cálculo: o front envia o pedido para a API de enfileiramento, que publica no RabbitMQ. Em seguida, o front se conecta à API de notificação para abrir o hub do SignalR. A API de notificação consome a fila, soma e envia os avisos pelo SignalR, que voltam ao front e fecham o ciclo.";

export const PECAS_DA_ARQUITETURA: readonly (readonly string[])[] = [
  ["Front"],
  ["API de", "enfileiramento"],
  ["RabbitMQ"],
  ["API de", "notificação"],
  ["SignalR"],
];

export const ROTULOS_DO_DIAGRAMA = {
  retorno: "avisos",
  conexao: "abre o hub",
};

export const LARGURA_DO_DIAGRAMA = 340;
export const ALTURA_DO_DIAGRAMA = 360;
export const LARGURA_DA_PECA = 120;
export const ALTURA_DA_PECA = 48;
export const PASSO_VERTICAL = 76;

export const CENTRO_DO_DIAGRAMA = LARGURA_DO_DIAGRAMA / 2;
export const ORIGEM_X_DA_PECA = CENTRO_DO_DIAGRAMA - LARGURA_DA_PECA / 2;
export const BORDA_DIREITA_DA_PECA = ORIGEM_X_DA_PECA + LARGURA_DA_PECA;
export const FAIXA_ESQUERDA = 70;
export const FAIXA_DIREITA = LARGURA_DO_DIAGRAMA - FAIXA_ESQUERDA;
export const X_DO_ROTULO_DO_RETORNO = FAIXA_ESQUERDA - 8;
export const X_DO_ROTULO_DA_CONEXAO = FAIXA_DIREITA + 8;

export const INDICE_DA_SETA_INVERTIDA = 2;

const CENTRO_DA_PRIMEIRA_PECA = 2 + ALTURA_DA_PECA / 2;
const INDICE_DA_API_DE_NOTIFICACAO = 3;
const INDICE_DO_SIGNALR = 4;

export const Y_DO_FRONT = CENTRO_DA_PRIMEIRA_PECA;
export const Y_DA_API_DE_NOTIFICACAO =
  INDICE_DA_API_DE_NOTIFICACAO * PASSO_VERTICAL + CENTRO_DA_PRIMEIRA_PECA;
export const Y_DO_SIGNALR =
  INDICE_DO_SIGNALR * PASSO_VERTICAL + CENTRO_DA_PRIMEIRA_PECA;

const PONTA_DA_SETA = 7;

export const CAMINHO_DO_RETORNO =
  `M${ORIGEM_X_DA_PECA} ${Y_DO_SIGNALR} H${FAIXA_ESQUERDA} V${Y_DO_FRONT} H${ORIGEM_X_DA_PECA}` +
  ` M${ORIGEM_X_DA_PECA - PONTA_DA_SETA} ${Y_DO_FRONT - 6} L${ORIGEM_X_DA_PECA} ${Y_DO_FRONT} L${ORIGEM_X_DA_PECA - PONTA_DA_SETA} ${Y_DO_FRONT + 6}`;

export const CAMINHO_DA_CONEXAO =
  `M${BORDA_DIREITA_DA_PECA} ${Y_DO_FRONT} H${FAIXA_DIREITA} V${Y_DA_API_DE_NOTIFICACAO} H${BORDA_DIREITA_DA_PECA}` +
  ` M${BORDA_DIREITA_DA_PECA + PONTA_DA_SETA} ${Y_DA_API_DE_NOTIFICACAO - 6} L${BORDA_DIREITA_DA_PECA} ${Y_DA_API_DE_NOTIFICACAO} L${BORDA_DIREITA_DA_PECA + PONTA_DA_SETA} ${Y_DA_API_DE_NOTIFICACAO + 6}`;

export const Y_DO_ROTULO_DO_RETORNO = (Y_DO_FRONT + Y_DO_SIGNALR) / 2;
export const Y_DO_ROTULO_DA_CONEXAO = (Y_DO_FRONT + Y_DA_API_DE_NOTIFICACAO) / 2;
