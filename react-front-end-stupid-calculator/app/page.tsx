import FormularioDeCalculo from "@/components/formularioDeCalculo/formularioDeCalculo";
import LinhaDoTempoDoCalculo from "@/components/linhaDoTempoDoCalculo/linhaDoTempoDoCalculo";
import { TEXTOS } from "@/constants/calculo";
import estilos from "./page.module.scss";
import Footer from "@/components/footer/footerPagina";
import SecaoComoFunciona from "@/components/secaoComoFunciona/secaoComoFunciona";
import SetaDeRolagem from "@/components/setaDeRolagem/setaDeRolagem";

export default function Home() {
  return (
    <main className={estilos.pagina}>
      <div className={estilos.topo}>
        <h1 className={estilos.titulo}>{TEXTOS.titulo}</h1>
        <LinhaDoTempoDoCalculo />
      </div>
      <FormularioDeCalculo />
      <SetaDeRolagem />
      <SecaoComoFunciona />
      <Footer />
    </main>
  );
}
