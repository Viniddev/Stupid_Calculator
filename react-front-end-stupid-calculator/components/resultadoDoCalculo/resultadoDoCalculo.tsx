"use client";

import Label from "@/components/ui/label/label";
import { TEXTOS } from "@/constants/calculo";
import { useAppSelector } from "@/store/hooks";
import { selecionarSoma } from "@/store/slices/calculoSlice";
import estilos from "./resultadoDoCalculo.module.scss";

export default function ResultadoDoCalculo() {
  const soma = useAppSelector(selecionarSoma);

  return (
    <div className={estilos.resultado}>
      <Label htmlFor="soma">{TEXTOS.soma}</Label>
      <output id="soma" htmlFor="primeiraParcela segundaParcela" className={estilos.valor}>
        {soma ?? TEXTOS.semResultado}
      </output>
    </div>
  );
}
