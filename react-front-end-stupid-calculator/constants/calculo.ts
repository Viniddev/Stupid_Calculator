import type { SituacaoDaEtapa, StatusDoCalculo } from "@/@types/ICalculo";

export const MENOR_INTEIRO = -2_147_483_648;
export const MAIOR_INTEIRO = 2_147_483_647;

export const URL_DA_API_DE_ENFILEIRAMENTO =
  process.env.NEXT_PUBLIC_URL_API_ENFILEIRAMENTO ?? "http://localhost:5075";

export const ROTA_AGENDAR_CALCULO = "/api/v1/agendar-calculo";

export const URL_DO_HUB_DE_CALCULOS =
  process.env.NEXT_PUBLIC_URL_HUB_CALCULOS ?? "http://localhost:5279/hubs/calculos";

// Nomes definidos em WebSocket.Domain/Constantes/ConstantesDoHub.cs: mudou lá, muda aqui.
export const METODO_ENTRAR_NO_CALCULO = "EntrarNoCalculo";
export const EVENTO_STATUS_ATUALIZADO = "StatusAtualizado";

export const ORDEM_DOS_STATUS: Record<StatusDoCalculo, number> = {
  Requested: 0,
  Queued: 1,
  Processing: 2,
  Completed: 3,
  Failed: 3,
};

export const ETAPAS: ReadonlyArray<{ status: StatusDoCalculo; rotulo: string }> = [
  { status: "Requested", rotulo: "Cálculo solicitado" },
  { status: "Queued", rotulo: "Cálculo na fila" },
  { status: "Processing", rotulo: "Cálculo em processamento" },
  { status: "Completed", rotulo: "Cálculo pronto" },
];

export const ROTULO_DE_FALHA = "Cálculo falhou";

export const SITUACOES_DA_ETAPA: Record<SituacaoDaEtapa, string> = {
  pendente: "pendente",
  atual: "em andamento",
  concluida: "concluída",
  falhou: "com erro",
};

export const SIMBOLOS_DA_ETAPA: Record<SituacaoDaEtapa, string> = {
  pendente: "",
  atual: "●",
  concluida: "✓",
  falhou: "✕",
};

export const TEXTOS = {
  titulo: "Stupid Calculator",
  descricao: "A soma de dois números, do jeito mais complicado possível.",
  andamento: "Andamento do cálculo",
  primeiraParcela: "Primeira parcela",
  segundaParcela: "Segunda parcela",
  soma: "Soma",
  semResultado: "x",
  calcular: "Calcular",
  calculando: "Calculando…",
  operacaoAtual: "Operação: soma",
  operacaoPremium: "Mudar a operação é apenas para usuários premium.",
};

export const MENSAGENS = {
  parcelaObrigatoria: "Informe um número.",
  parcelaNaoInteira: "Use apenas números inteiros.",
  parcelaForaDoLimite: `Use um valor entre ${MENOR_INTEIRO} e ${MAIOR_INTEIRO}.`,
  falhaNoEnvio: "Não foi possível enviar o cálculo. Tente novamente.",
  somaForaDoLimite: "O resultado passou do limite suportado.",
};
