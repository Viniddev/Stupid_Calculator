// Só o digest pode ir para a tela: mensagem e pilha podem carregar detalhes internos.
export function obterCodigoDeReferencia(erro: unknown): string | null {
  if (
    typeof erro === "object" &&
    erro !== null &&
    "digest" in erro &&
    typeof erro.digest === "string"
  ) {
    return erro.digest;
  }

  return null;
}
