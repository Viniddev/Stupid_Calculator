import Link from "next/link";
import type { ComponentProps } from "react";
import estilos from "./linkDeAcao.module.scss";

export default function LinkDeAcao(props: ComponentProps<typeof Link>) {
  return <Link {...props} className={estilos.link} />;
}
