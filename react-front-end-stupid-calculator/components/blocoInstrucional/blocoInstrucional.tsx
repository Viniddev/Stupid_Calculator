import type { IBlocoInstrucionalProps } from "@/@types/IInstrucional";
import estilos from "./blocoInstrucional.module.scss";

export default function BlocoInstrucional({
  titulo,
  texto,
  descricaoDaIlustracao,
  invertido = false,
  children,
}: IBlocoInstrucionalProps) {
  const classes = invertido
    ? `${estilos.bloco} ${estilos.invertido}`
    : estilos.bloco;

  return (
    <article className={classes}>
      <div className={estilos.texto}>
        <h4 className={estilos.titulo}>{titulo}</h4>
        <p className={estilos.paragrafo}>{texto}</p>
      </div>
      <figure className={estilos.ilustracao} aria-label={descricaoDaIlustracao}>
        {children}
      </figure>
    </article>
  );
}
