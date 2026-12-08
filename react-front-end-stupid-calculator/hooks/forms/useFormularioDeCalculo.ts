import type { SubmitEvent } from "react";
import { MENSAGENS } from "@/constants/calculo";
import { useAcompanhamentoDoCalculo } from "@/hooks/calculo/useAcompanhamentoDoCalculo";
import { useCampoDeParcela } from "@/hooks/forms/useCampoDeParcela";
import { servicoDeCalculo } from "@/services/servicoDeCalculo";
import { useAppDispatch, useAppSelector } from "@/store/hooks";
import {
  calculoAceito,
  envioFalhou,
  envioIniciado,
  selecionarEmAndamento,
} from "@/store/slices/calculoSlice";

export function useFormularioDeCalculo() {
  const primeiraParcela = useCampoDeParcela();
  const segundaParcela = useCampoDeParcela();
  const emAndamento = useAppSelector(selecionarEmAndamento);
  const despachar = useAppDispatch();

  useAcompanhamentoDoCalculo();

  async function enviar(evento: SubmitEvent<HTMLFormElement>) {
    evento.preventDefault();

    const primeiroValor = primeiraParcela.validar();
    const segundoValor = segundaParcela.validar();

    if (primeiroValor === null || segundoValor === null) {
      return;
    }

    despachar(envioIniciado());

    try {
      const resposta = await servicoDeCalculo.solicitar({
        primeiraParcela: primeiroValor,
        segundaParcela: segundoValor,
      });
      despachar(
        resposta.success
          ? calculoAceito(resposta.data)
          : envioFalhou(resposta.message || MENSAGENS.falhaNoEnvio),
      );
    } catch {
      despachar(envioFalhou(MENSAGENS.falhaNoEnvio));
    }
  }

  return { primeiraParcela, segundaParcela, emAndamento, enviar };
}
