import type {
  IBlocoInstrucional,
  ITopicoInstrucional,
} from "@/@types/IInstrucional";

export const ID_DA_SECAO_INSTRUCIONAL = "como-funciona";
export const ID_DO_TITULO_INSTRUCIONAL = `${ID_DA_SECAO_INSTRUCIONAL}-titulo`;

export const TEXTOS_INSTRUCIONAIS = {
  titulo: "Como essa zoeira funciona",
  descricao:
    "Somar dois números aqui passa por uma fila, duas APIs e uma conexão em tempo real. Veja o caminho que o seu cálculo percorre antes de voltar com a resposta.",
  fecho:
    "Isto é uma sátira de overengineering: somar dois números não exige nada disso. Mas cada peça foi implementada como em produção, com validação, fila durável e confirmação de entrega.",
};

export const TOPICOS_INSTRUCIONAIS: ReadonlyArray<ITopicoInstrucional> = [
  {
    chave: "filas",
    titulo: "Mensageria",
    descricao: "Como o pedido fica guardado até ser processado.",
  },
  {
    chave: "websocket",
    titulo: "Tempo real",
    descricao: "Como a resposta chega até você sem ficar perguntando.",
  },
  {
    chave: "estrutura",
    titulo: "Arquitetura",
    descricao: "Quais são as peças e como se conectam.",
  },
];

export const BLOCOS_INSTRUCIONAIS: ReadonlyArray<IBlocoInstrucional> = [
  {
    id: "fila-de-mensagens",
    topico: "filas",
    titulo: "Uma fila entre o pedido e o processamento",
    texto:
      "A API de enfileiramento não calcula nada: valida o pedido, publica no RabbitMQ e responde na hora. Quem pediu não fica esperando, e a conta é feita depois, por outro serviço.",
    ilustracao: "filaDeMensagens",
    descricaoDaIlustracao:
      "Mensagens em uma fila, aguardando para serem processadas uma a uma.",
  },
  {
    id: "confirmacao-de-entrega",
    topico: "filas",
    titulo: "A mensagem só sai da fila depois de processada",
    texto:
      "A fila é durável: sobrevive a uma reinicialização do broker. O consumidor confirma (ack) cada mensagem só depois de concluir o processamento e pega uma por vez.",
    ilustracao: "confirmacaoDeEntrega",
    descricaoDaIlustracao:
      "Uma mensagem que só recebe a confirmação de entrega depois de processada.",
  },
  {
    id: "polling-ou-conexao-aberta",
    topico: "websocket",
    titulo: "Perguntar toda hora não é uma boa ideia",
    texto:
      "Sem tempo real, o front teria que consultar o servidor a cada instante para saber se o resultado saiu. Isso gera requisições inúteis e um atraso entre a resposta ficar pronta e você vê-la.",
    ilustracao: "polling",
    descricaoDaIlustracao:
      "Um cliente consultando o servidor repetidas vezes e ouvindo que o resultado ainda não está pronto.",
  },
  {
    id: "uma-sala-por-calculo",
    topico: "websocket",
    titulo: "Uma sala por cálculo",
    texto:
      "O SignalR mantém uma conexão aberta e o servidor avisa cada mudança de estado: Requested, Queued, Processing e Completed (ou Failed, se algo der errado). Cada cálculo tem o próprio grupo, e só quem o acompanha recebe os avisos.",
    ilustracao: "conexaoAberta",
    descricaoDaIlustracao:
      "Uma conexão aberta entre o servidor e o navegador, por onde os avisos de status chegam sozinhos.",
  },
  {
    id: "quem-faz-o-que",
    topico: "estrutura",
    titulo: "Quem faz o quê",
    texto:
      "O front envia o pedido à API de enfileiramento, que o publica no RabbitMQ. Em seguida, o front abre uma conexão com a API de notificação para entrar no hub. Ela consome a fila, soma os números e informa cada etapa pelo SignalR, que devolve os avisos ao front. São quatro peças para uma conta de somar.",
    ilustracao: "arquitetura",
    descricaoDaIlustracao:
      "Diagrama com o front, a API de enfileiramento, o RabbitMQ, a API de notificação e o SignalR em ciclo fechado, e o front conectando-se à API de notificação para abrir o hub.",
  },
];
