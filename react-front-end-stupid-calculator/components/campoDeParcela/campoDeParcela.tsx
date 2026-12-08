import type { ICampoDeParcelaProps } from "@/@types/IFormulario";
import Input from "@/components/ui/input/input";
import Label from "@/components/ui/label/label";
import estilos from "./campoDeParcela.module.scss";

export default function CampoDeParcela({
  id,
  rotulo,
  campo,
  desabilitado,
}: ICampoDeParcelaProps) {
  const idDoErro = `${id}-erro`;

  return (
    <div className={estilos.campo}>
      <Label htmlFor={id}>{rotulo}</Label>
      <Input
        id={id}
        name={id}
        type="text"
        inputMode="numeric"
        autoComplete="off"
        value={campo.valor}
        onChange={(evento) => campo.alterar(evento.target.value)}
        disabled={desabilitado}
        aria-invalid={campo.erro !== null}
        aria-describedby={campo.erro ? idDoErro : undefined}
      />
      {campo.erro && (
        <p id={idDoErro} className={estilos.erro}>
          {campo.erro}
        </p>
      )}
    </div>
  );
}
