import type { ComponentProps } from "react";
import estilos from "./button.module.scss";

export default function Button(props: ComponentProps<"button">) {
  return <button {...props} className={estilos.button} />;
}
