export interface ICampoDeParcela {
  valor: string;
  erro: string | null;
  alterar: (valor: string) => void;
}

export interface ICampoDeParcelaProps {
  id: string;
  rotulo: string;
  campo: ICampoDeParcela;
  desabilitado: boolean;
}

export type ResultadoDaValidacao =
  | { valor: number; erro: null }
  | { valor: null; erro: string };
