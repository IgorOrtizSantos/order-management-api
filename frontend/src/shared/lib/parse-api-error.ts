import axios from 'axios';
import type { ApiErrorPayload, ParsedApiError } from '@/shared/api/api-error.types';
export function parseApiError(error: unknown): ParsedApiError {
  if (axios.isAxiosError<ApiErrorPayload>(error)) {
    const status = error.response?.status;
    if (!error.response) return { message: 'Não foi possível conectar à API.', details: [], status };
    const data = error.response.data;
    const details = Array.isArray(data?.errors) ? data.errors : data?.errors ? Object.entries(data.errors).flatMap(([k, v]) => v.map((m) => `${k}: ${m}`)) : [];
    return { message: data?.message || (status === 401 ? 'Sessão expirada. Faça login novamente.' : 'Erro ao processar solicitação.'), details, status };
  }
  return { message: 'Erro inesperado.', details: [] };
}
