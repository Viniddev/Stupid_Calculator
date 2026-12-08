import type { ITelaDeStatusProps } from "@/@types/ITelas";
import estilos from "./telaDeStatus.module.scss";

export default function TelaDeStatus({
  codigo,
  titulo,
  mensagem,
  children,
}: ITelaDeStatusProps) {
  return (
    <main className={estilos.tela}>
      <p className={estilos.codigo} aria-hidden="true">
        {codigo}
      </p>
      <h1 className={estilos.titulo}>{titulo}</h1>
      <p className={estilos.mensagem}>{mensagem}</p>
      {children}
    </main>
  );
}
