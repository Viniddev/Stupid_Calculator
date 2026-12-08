import type { ResultadoDaValidacao } from "@/@types/IFormulario";
import { MAIOR_INTEIRO, MENOR_INTEIRO, MENSAGENS } from "@/constants/calculo";

export function cabeEmInteiro(valor: number): boolean {
  return valor >= MENOR_INTEIRO && valor <= MAIOR_INTEIRO;
}

export function validarParcela(texto: string): ResultadoDaValidacao {
  const limpo = texto.trim();

  if (!limpo) {
    return { valor: null, erro: MENSAGENS.parcelaObrigatoria };
  }

  if (!/^-?\d+$/.test(limpo)) {
    return { valor: null, erro: MENSAGENS.parcelaNaoInteira };
  }

  const valor = Number(limpo);

  if (!cabeEmInteiro(valor)) {
    return { valor: null, erro: MENSAGENS.parcelaForaDoLimite };
  }

  return { valor, erro: null };
}
