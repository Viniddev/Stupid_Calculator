"use client";

import { useState, type PropsWithChildren } from "react";
import { Provider } from "react-redux";
import { criarStore } from "@/store/store";

export default function StoreProvider({ children }: PropsWithChildren) {
  const [store] = useState(criarStore);

  return <Provider store={store}>{children}</Provider>;
}
