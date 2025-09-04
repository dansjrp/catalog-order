export interface ApiResponse<T> {
  data: T;
  codRetorno: number;
  mensagem?: string;
}