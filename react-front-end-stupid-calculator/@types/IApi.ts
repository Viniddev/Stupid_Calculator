export type IRespostaDaApi<TDados> =
  | { success: true; data: TDados }
  | { success: false; message: string };
