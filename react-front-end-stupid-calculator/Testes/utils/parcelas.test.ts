import { describe, expect, it } from "vitest";
import { MENSAGENS } from "@/constants/calculo";
import { validarParcela } from "@/utils/parcelas";

describe("validarParcela", () => {
  it.each([
    ["6", 6],
    [" 3 ", 3],
    ["-7", -7],
    ["0", 0],
    ["2147483647", 2147483647],
    ["-2147483648", -2147483648],
  ])('aceita "%s"', (texto, esperado) => {
    expect(validarParcela(texto)).toEqual({ valor: esperado, erro: null });
  });

  it.each(["", "   "])('exige um número quando recebe "%s"', (texto) => {
    expect(validarParcela(texto)).toEqual({
      valor: null,
      erro: MENSAGENS.parcelaObrigatoria,
    });
  });

  it.each(["1.5", "1,5", "1e3", "abc", "+1", "0x10", "--2"])(
    'recusa "%s" por não ser inteiro',
    (texto) => {
      expect(validarParcela(texto)).toEqual({
        valor: null,
        erro: MENSAGENS.parcelaNaoInteira,
      });
    },
  );

  it.each(["2147483648", "-2147483649"])('recusa "%s" fora de 32 bits', (texto) => {
    expect(validarParcela(texto)).toEqual({
      valor: null,
      erro: MENSAGENS.parcelaForaDoLimite,
    });
  });
});
