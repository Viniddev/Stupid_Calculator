import { useAppSelector } from "@/store/hooks";
import { selecionarEnviando, selecionarStatus } from "@/store/slices/calculoSlice";
import { montarEtapas } from "@/utils/etapas";

export function useLinhaDoTempo() {
  const status = useAppSelector(selecionarStatus);
  const enviando = useAppSelector(selecionarEnviando);
  const etapas = montarEtapas(status, enviando);

  const emDestaque =
    status === "Completed"
      ? etapas.at(-1)
      : etapas.find(({ situacao }) => situacao === "atual" || situacao === "falhou");

  return { etapas, anuncio: emDestaque?.rotulo ?? "" };
}
