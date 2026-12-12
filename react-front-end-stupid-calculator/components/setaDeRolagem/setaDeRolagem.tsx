import { SETA_DE_ROLAGEM } from "@/constants/setaDeRolagem";
import estilos from "./setaDeRolagem.module.scss";

export default function SetaDeRolagem() {
  return (
    <a
      className={estilos.seta}
      href={SETA_DE_ROLAGEM.ancora}
      aria-label={SETA_DE_ROLAGEM.rotulo}
    >
      <svg
        className={estilos.icone}
        viewBox="0 0 24 24"
        width="24"
        height="24"
        fill="none"
        stroke="currentColor"
        strokeWidth="2.5"
        strokeLinecap="round"
        strokeLinejoin="round"
        aria-hidden="true"
        focusable="false"
      >
        <path d="M6 9l6 6 6-6" />
      </svg>
    </a>
  );
}
