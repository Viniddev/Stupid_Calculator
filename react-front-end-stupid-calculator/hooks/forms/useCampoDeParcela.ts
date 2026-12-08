import { useState } from "react";
import { useAppDispatch } from "@/store/hooks";
import { calculoReiniciado } from "@/store/slices/calculoSlice";
import { validarParcela } from "@/utils/parcelas";

export function useCampoDeParcela() {
  const [valor, setValor] = useState("");
  const [erro, setErro] = useState<string | null>(null);
  const despachar = useAppDispatch();

  function alterar(novoValor: string) {
    setValor(novoValor);
    setErro(null);
    despachar(calculoReiniciado());
  }

  function validar(): number | null {
    const resultado = validarParcela(valor);
    setErro(resultado.erro);

    return resultado.valor;
  }

  return { valor, erro, alterar, validar };
}
