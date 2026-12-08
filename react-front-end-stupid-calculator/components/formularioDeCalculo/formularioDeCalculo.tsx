"use client";

import AvisoDoCalculo from "@/components/avisoDoCalculo/avisoDoCalculo";
import CampoDeParcela from "@/components/campoDeParcela/campoDeParcela";
import OperadorDeSoma from "@/components/operadorDeSoma/operadorDeSoma";
import ResultadoDoCalculo from "@/components/resultadoDoCalculo/resultadoDoCalculo";
import Button from "@/components/ui/button/button";
import { TEXTOS } from "@/constants/calculo";
import { useFormularioDeCalculo } from "@/hooks/forms/useFormularioDeCalculo";
import estilos from "./formularioDeCalculo.module.scss";

export default function FormularioDeCalculo() {
  const { primeiraParcela, segundaParcela, emAndamento, enviar } =
    useFormularioDeCalculo();

  return (
    <form className={estilos.formulario} onSubmit={enviar} noValidate>
      <div className={estilos.conta}>
        <CampoDeParcela
          id="primeiraParcela"
          rotulo={TEXTOS.primeiraParcela}
          campo={primeiraParcela}
          desabilitado={emAndamento}
        />
        <OperadorDeSoma />
        <CampoDeParcela
          id="segundaParcela"
          rotulo={TEXTOS.segundaParcela}
          campo={segundaParcela}
          desabilitado={emAndamento}
        />
        <span className={estilos.operador} aria-hidden="true">
          =
        </span>
        <ResultadoDoCalculo />
      </div>
      <Button type="submit" disabled={emAndamento}>
        {emAndamento ? TEXTOS.calculando : TEXTOS.calcular}
      </Button>
      <AvisoDoCalculo />
    </form>
  );
}
