import { render } from "@testing-library/react";
import type { ReactElement } from "react";
import { Provider } from "react-redux";
import { criarStore } from "@/store/store";

export function renderizarComStore(elemento: ReactElement) {
  const store = criarStore();

  return { store, ...render(<Provider store={store}>{elemento}</Provider>) };
}
