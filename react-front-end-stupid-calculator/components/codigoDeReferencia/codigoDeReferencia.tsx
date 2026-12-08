import type { ICodigoDeReferenciaProps } from "@/@types/ITelas";
import { ROTULO_DO_CODIGO_DE_REFERENCIA } from "@/constants/telas";
import { obterCodigoDeReferencia } from "@/utils/erro";
import estilos from "./codigoDeReferencia.module.scss";

export default function CodigoDeReferencia({ error }: ICodigoDeReferenciaProps) {
  const codigo = obterCodigoDeReferencia(error);

  if (!codigo) {
    return null;
  }

  return (
    <p className={estilos.referencia}>
      {ROTULO_DO_CODIGO_DE_REFERENCIA} <code>{codigo}</code>
    </p>
  );
}
