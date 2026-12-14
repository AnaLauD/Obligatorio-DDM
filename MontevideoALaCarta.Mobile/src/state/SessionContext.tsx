import { createContext, useContext, useEffect, useMemo, useState, type ReactNode } from 'react';
import { api, jsonBody } from '@/src/lib/api';
import { clearSession, readSession, saveSession } from '@/src/lib/storage';
import type { AuthResponse } from '@/src/types';

interface SessionContextValue {
  session: AuthResponse | null;
  ready: boolean;
  error: string;
  login: (email: string, password: string) => Promise<void>;
  logout: () => Promise<void>;
}

const SessionContext = createContext<SessionContextValue | null>(null);

export function SessionProvider({ children }: { children: ReactNode }) {
  const [session, setSession] = useState<AuthResponse | null>(null);
  const [ready, setReady] = useState(false);
  const [error, setError] = useState('');

  useEffect(() => {
    readSession()
      .then(setSession)
      .catch(reason => setError(reason instanceof Error ? reason.message : 'No se pudo recuperar la sesión guardada.'))
      .finally(() => setReady(true));
  }, []);

  const value = useMemo<SessionContextValue>(() => ({
    session,
    ready,
    error,
    async login(email, password) {
      const authenticated = await api<AuthResponse>('/api/Auth/login', {
        method: 'POST',
        auth: false,
        body: jsonBody({ email, password }),
      });
      await saveSession(authenticated);
      setSession(authenticated);
      setError('');
    },
    async logout() {
      await clearSession();
      setSession(null);
    },
  }), [session, ready, error]);

  return <SessionContext.Provider value={value}>{children}</SessionContext.Provider>;
}

export function useSession() {
  const context = useContext(SessionContext);
  if (!context) throw new Error('useSession debe utilizarse dentro de SessionProvider');
  return context;
}
