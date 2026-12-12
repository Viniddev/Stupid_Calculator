import BlocoInstrucional from "@/components/blocoInstrucional/blocoInstrucional";
import { ILUSTRACOES } from "@/constants/mapaDeIlustracoes";
import {
  BLOCOS_INSTRUCIONAIS,
  ID_DA_SECAO_INSTRUCIONAL,
  ID_DO_TITULO_INSTRUCIONAL,
  TEXTOS_INSTRUCIONAIS,
  TOPICOS_INSTRUCIONAIS,
} from "@/constants/instrucional";
import { agruparBlocosPorTopico } from "@/utils/agruparBlocosPorTopico";
import estilos from "./secaoComoFunciona.module.scss";

export default function SecaoComoFunciona() {
  const grupos = agruparBlocosPorTopico(
    TOPICOS_INSTRUCIONAIS,
    BLOCOS_INSTRUCIONAIS,
  );

  return (
    <section
      id={ID_DA_SECAO_INSTRUCIONAL}
      aria-labelledby={ID_DO_TITULO_INSTRUCIONAL}
      className={estilos.secao}
    >
      <header className={estilos.cabecalho}>
        <h2 id={ID_DO_TITULO_INSTRUCIONAL} className={estilos.titulo}>
          {TEXTOS_INSTRUCIONAIS.titulo}
        </h2>
        <p className={estilos.descricao}>{TEXTOS_INSTRUCIONAIS.descricao}</p>
      </header>
      {grupos.map(({ topico, blocos }) => (
        <div key={topico.chave} className={estilos.topico}>
          <div className={estilos.cabecalhoDoTopico}>
            <h3 className={estilos.tituloDoTopico}>{topico.titulo}</h3>
            <p className={estilos.descricao}>{topico.descricao}</p>
          </div>
          {blocos.map((bloco) => {
            const Ilustracao = ILUSTRACOES[bloco.ilustracao];

            return (
              <BlocoInstrucional
                key={bloco.id}
                titulo={bloco.titulo}
                texto={bloco.texto}
                descricaoDaIlustracao={bloco.descricaoDaIlustracao}
                invertido={bloco.invertido}
              >
                <Ilustracao />
              </BlocoInstrucional>
            );
          })}
        </div>
      ))}
      <p className={estilos.fecho}>{TEXTOS_INSTRUCIONAIS.fecho}</p>
    </section>
  );
}
