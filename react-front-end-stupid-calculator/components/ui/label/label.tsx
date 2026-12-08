"use client";

import { Root } from "@radix-ui/react-label";
import type { ComponentProps } from "react";
import estilos from "./label.module.scss";

export default function Label(props: ComponentProps<typeof Root>) {
  return <Root {...props} className={estilos.label} />;
}
