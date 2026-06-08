export type ApiErrorPayload = { message?: string; errors?: string[] | Record<string, string[]> };
export type ParsedApiError = { message: string; details: string[]; status?: number };
