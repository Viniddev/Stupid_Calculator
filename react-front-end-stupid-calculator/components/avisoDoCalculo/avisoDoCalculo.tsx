"use client";

import { useAppSelector } from "@/store/hooks";
import { selecionarMensagemDeErro } from "@/store/slices/calculoSlice";
import estilos from "./avisoDoCalculo.module.scss";

export default function AvisoDoCalculo() {
  const mensagem = useAppSelector(selecionarMensagemDeErro);

  if (!mensagem) {
    return null;
  }

  return (
    <p role="alert" className={estilos.aviso}>
      {mensagem}
    </p>
  );
}
