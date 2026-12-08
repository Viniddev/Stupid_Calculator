import { CARREGANDO, CIRCULOS_DE_CARREGAMENTO } from "@/constants/telas";
import estilos from "./indicadorDeCarregamento.module.scss";

export default function IndicadorDeCarregamento() {
  return (
    <main className={estilos.carregamento}>
      <div className={estilos.circulos} aria-hidden="true">
        {CIRCULOS_DE_CARREGAMENTO.map((circulo) => (
          <span key={circulo} className={estilos.circulo} />
        ))}
      </div>
      <p role="status" className={estilos.texto}>
        {CARREGANDO}
      </p>
    </main>
  );
}
