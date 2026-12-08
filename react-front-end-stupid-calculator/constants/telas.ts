import type { ITextosDaTela } from "@/@types/ITelas";

export const TELA_NAO_ENCONTRADA: ITextosDaTela = {
  codigo: "404",
  titulo: "404: essa conta não fecha",
  mensagem: "Somamos tudo duas vezes e esse endereço não apareceu no resultado.",
  acao: "Voltar para a calculadora",
};

export const TELA_DE_ERRO: ITextosDaTela = {
  codigo: "NaN",
  titulo: "Deu erro na conta",
  mensagem: "Nem com duas APIs e um broker a gente conseguiu mostrar esta página.",
  acao: "Tentar de novo",
};

export const TELA_DE_ERRO_GLOBAL: ITextosDaTela = {
  codigo: "÷0",
  titulo: "A calculadora quebrou inteira",
  mensagem: "Alguém dividiu por zero, e olha que aqui só era para somar.",
  acao: "Tentar de novo",
};

export const CARREGANDO = "Carregando a soma…";
export const ROTULO_DO_CODIGO_DE_REFERENCIA = "Código de referência:";
export const CIRCULOS_DE_CARREGAMENTO = [1, 2, 3, 4];
