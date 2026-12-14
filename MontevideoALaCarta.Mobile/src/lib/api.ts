import { API_BASE_URL } from '@/src/config/api';
import { readSession } from '@/src/lib/storage';

interface ApiOptions extends RequestInit {
  auth?: boolean;
}

export async function api<T>(path: string, options: ApiOptions = {}): Promise<T> {
  const { auth = true, headers: suppliedHeaders, ...requestOptions } = options;
  const headers = new Headers(suppliedHeaders);
  if (requestOptions.body && !headers.has('Content-Type')) {
    headers.set('Content-Type', 'application/json');
  }

  if (auth) {
    const session = await readSession();
    if (session?.token) headers.set('Authorization', `Bearer ${session.token}`);
  }

  let response: Response;
  try {
    response = await fetch(`${API_BASE_URL}${path}`, { ...requestOptions, headers });
  } catch (error) {
    const detail = error instanceof Error ? error.message : 'Error de conexión';
    throw new Error(`No se pudo conectar con la API (${API_BASE_URL}). ${detail}`);
  }

  if (!response.ok) {
    const body = await response.text();
    let message = body || `Error HTTP ${response.status}`;
    if (body) {
      try {
        const problem = JSON.parse(body) as { detail?: string; title?: string; message?: string };
        message = problem.detail || problem.title || problem.message || message;
      } catch {
        message = body;
      }
    }
    throw new Error(message);
  }

  if (response.status === 204) return undefined as T;
  return response.json() as Promise<T>;
}

export const jsonBody = (value: unknown) => JSON.stringify(value);
