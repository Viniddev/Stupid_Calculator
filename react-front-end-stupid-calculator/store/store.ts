import { combineReducers, configureStore } from "@reduxjs/toolkit";
import { calculoSlice } from "@/store/slices/calculoSlice";

// Fica fora de criarStore porque combineReducers chama Math.random(), que o
// cacheComponents do Next.js proíbe durante o pré-render.
const reducerRaiz = combineReducers({ calculo: calculoSlice.reducer });

export function criarStore() {
  return configureStore({ reducer: reducerRaiz });
}
