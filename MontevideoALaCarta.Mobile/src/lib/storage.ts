import { Platform } from 'react-native';
import * as SecureStore from 'expo-secure-store';
import type { AuthResponse } from '@/src/types';

const SESSION_KEY = 'montevideo-a-la-carta-session';

export async function readSession(): Promise<AuthResponse | null> {
  const raw = Platform.OS === 'web'
    ? (typeof window === 'undefined' ? null : window.localStorage.getItem(SESSION_KEY))
    : await SecureStore.getItemAsync(SESSION_KEY);

  if (!raw) return null;

  try {
    return JSON.parse(raw) as AuthResponse;
  } catch {
    await clearSession();
    return null;
  }
}

export async function saveSession(session: AuthResponse): Promise<void> {
  const raw = JSON.stringify(session);
  if (Platform.OS === 'web') {
    if (typeof window !== 'undefined') window.localStorage.setItem(SESSION_KEY, raw);
    return;
  }
  await SecureStore.setItemAsync(SESSION_KEY, raw);
}

export async function clearSession(): Promise<void> {
  if (Platform.OS === 'web') {
    if (typeof window !== 'undefined') window.localStorage.removeItem(SESSION_KEY);
    return;
  }
  await SecureStore.deleteItemAsync(SESSION_KEY);
}
