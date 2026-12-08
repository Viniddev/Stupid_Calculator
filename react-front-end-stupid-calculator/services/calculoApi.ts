import type { IRespostaDaApi } from "@/@types/IApi";
import type { ICalculoAceito, IParcelas } from "@/@types/ICalculo";
import { ROTA_AGENDAR_CALCULO, URL_DA_API_DE_ENFILEIRAMENTO } from "@/constants/calculo";

export async function agendarCalculo(
  parcelas: IParcelas,
): Promise<IRespostaDaApi<ICalculoAceito>> {
  const resposta = await fetch(`${URL_DA_API_DE_ENFILEIRAMENTO}${ROTA_AGENDAR_CALCULO}`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(parcelas),
  });

  return resposta.json();
}
