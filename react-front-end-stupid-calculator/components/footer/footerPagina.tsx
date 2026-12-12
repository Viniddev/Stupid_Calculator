import { TEXTOS_DO_RODAPE } from "@/constants/rodape";
import estilos from "./footer.module.scss";

export default function Footer() {
  return (
    <footer className={estilos.rodape}>
      <p className={estilos.chamada}>{TEXTOS_DO_RODAPE.chamada}</p>
      <a
        className={estilos.email}
        href={`mailto:${TEXTOS_DO_RODAPE.email}`}
      >
        {TEXTOS_DO_RODAPE.email}
      </a>
    </footer>
  );
}
