import { useEffect } from "react";
import { servicoDeCalculo } from "@/services/servicoDeCalculo";
import { useAppDispatch, useAppSelector } from "@/store/hooks";
import { selecionarCalculoId, statusAtualizado } from "@/store/slices/calculoSlice";

export function useAcompanhamentoDoCalculo(): void {
  const calculoId = useAppSelector(selecionarCalculoId);
  const despachar = useAppDispatch();

  useEffect(() => {
    if (!calculoId) {
      return;
    }

    return servicoDeCalculo.acompanhar(calculoId, (atualizacao) =>
      despachar(statusAtualizado(atualizacao)),
    );
  }, [calculoId, despachar]);
}
