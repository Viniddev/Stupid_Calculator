import { useDispatch, useSelector } from "react-redux";
import type { DespachoGlobal, EstadoGlobal } from "@/@types/IStore";

export const useAppDispatch = useDispatch.withTypes<DespachoGlobal>();
export const useAppSelector = useSelector.withTypes<EstadoGlobal>();
