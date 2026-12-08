import type { ComponentProps } from "react";
import estilos from "./input.module.scss";

export default function Input(props: ComponentProps<"input">) {
  return <input {...props} className={estilos.input} />;
}
