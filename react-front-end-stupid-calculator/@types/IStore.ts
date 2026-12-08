import type { criarStore } from "@/store/store";

export type Store = ReturnType<typeof criarStore>;
export type EstadoGlobal = ReturnType<Store["getState"]>;
export type DespachoGlobal = Store["dispatch"];
