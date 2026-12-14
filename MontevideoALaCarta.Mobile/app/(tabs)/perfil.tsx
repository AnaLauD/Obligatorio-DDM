import { useCallback, useEffect, useState } from 'react';
import { StyleSheet, Text, View } from 'react-native';
import { Button, Card, Choice, Field, Heading, Notice, Page, SectionTitle, commonStyles } from '@/src/components/ui';
import { api, jsonBody } from '@/src/lib/api';
import { useSession } from '@/src/state/SessionContext';
import { colors } from '@/src/theme';
import type { MenuProduct, Restaurant } from '@/src/types';

const demoAccounts = {
  admin: { email: 'admin@montevideoalacarta.uy', password: 'Admin123!' },
  client: { email: 'mateo.silva@cliente.com', password: 'Cliente123!' },
};

export default function ProfileScreen() {
  const { session, ready, error: sessionError, login, logout } = useSession();
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');
  const [message, setMessage] = useState('');
  const [signingIn, setSigningIn] = useState(false);
  const [products, setProducts] = useState<MenuProduct[]>([]);
  const [loadingProducts, setLoadingProducts] = useState(false);
  const [reportDates, setReportDates] = useState({ desde: new Date().toISOString().slice(0, 10), hasta: new Date().toISOString().slice(0, 10) });
  const [report, setReport] = useState('');
  const [reportError, setReportError] = useState('');
  const [loadingReport, setLoadingReport] = useState(false);

  const loadProducts = useCallback(async () => {
    if (session?.rol !== 'Administrador') return;
    setLoadingProducts(true);
    setError('');
    try {
      const restaurants = await api<Restaurant[]>('/api/Restaurantes');
      const allProducts: MenuProduct[] = [];
      for (const restaurant of restaurants) {
        const menu = await api<MenuProduct[]>(`/api/restaurantes/${restaurant.id}/menu?soloDisponibles=false`);
        allProducts.push(...menu);
      }
      setProducts(allProducts);
    } catch (reason) {
      setError(reason instanceof Error ? reason.message : 'No se pudieron cargar los productos.');
    } finally {
      setLoadingProducts(false);
    }
  }, [session]);

  useEffect(() => {
    if (session?.rol === 'Administrador') void loadProducts();
  }, [session?.rol, loadProducts]);

  async function submitLogin() {
    if (!email.trim() || !password) {
      setError('Ingresá email y contraseña.');
      return;
    }
    setSigningIn(true);
    setError('');
    setMessage('');
    try {
      await login(email.trim(), password);
      setPassword('');
      setMessage('Sesión iniciada correctamente.');
    } catch (reason) {
      setError(reason instanceof Error ? reason.message : 'No se pudo iniciar sesión.');
    } finally {
      setSigningIn(false);
    }
  }

  async function toggleAvailability(product: MenuProduct) {
    setError('');
    try {
      await api<void>(`/api/menu/productos/${product.id}/disponibilidad?disponible=${!product.disponible}`, { method: 'PATCH' });
      setProducts(current => current.map(item => item.id === product.id ? { ...item, disponible: !item.disponible } : item));
    } catch (reason) {
      setError(reason instanceof Error ? reason.message : 'No se pudo actualizar la disponibilidad.');
    }
  }

  async function loadReport(kind: 'ocupacion' | 'ventas') {
    if (!/^\d{4}-\d{2}-\d{2}$/.test(reportDates.desde) || !/^\d{4}-\d{2}-\d{2}$/.test(reportDates.hasta)) {
      setReportError('Ingresá fechas con formato AAAA-MM-DD.');
      return;
    }
    setLoadingReport(true);
    setReportError('');
    setReport('');
    try {
      const query = `desde=${encodeURIComponent(reportDates.desde)}&hasta=${encodeURIComponent(reportDates.hasta)}&formato=tabla`;
      const result = await api<unknown>(`/api/Informes/${kind}?${query}`);
      setReport(JSON.stringify(result, null, 2));
    } catch (reason) {
      setReportError(reason instanceof Error ? reason.message : 'No se pudo generar el informe.');
    } finally {
      setLoadingReport(false);
    }
  }

  async function submitLogout() {
    setError('');
    setMessage('');
    try {
      await logout();
      setMessage('Sesión cerrada.');
    } catch (reason) {
      setError(reason instanceof Error ? reason.message : 'No se pudo cerrar la sesión.');
    }
  }

  return (
    <Page>
      <Heading title="Perfil" subtitle="Tu cuenta y herramientas de Montevideo a la Carta." />
      {ready ? null : <Notice>Verificando sesión…</Notice>}
      {sessionError ? <Notice danger>{sessionError}</Notice> : null}
      {session ? (
        <Card>
          <View style={styles.accountIcon}><Text style={styles.accountInitial}>{session.email.slice(0, 1).toUpperCase()}</Text></View>
          <Text style={styles.email}>{session.email}</Text>
          <Text style={styles.role}>{session.rol}{session.clienteId ? ` · Cliente #${session.clienteId}` : ''}</Text>
          {message ? <Notice>{message}</Notice> : null}
          {error ? <Notice danger>{error}</Notice> : null}
          <Button title="Cerrar sesión" secondary onPress={() => void submitLogout()} />
        </Card>
      ) : (
        <Card>
          <SectionTitle>Iniciar sesión</SectionTitle>
          <Field label="Email" value={email} onChangeText={setEmail} placeholder="tu@email.com" keyboardType="email-address" />
          <Field label="Contraseña" value={password} onChangeText={setPassword} placeholder="Contraseña" secureTextEntry />
          <View style={styles.quickAccounts}>
            <Choice label="Rellenar admin" selected={email === demoAccounts.admin.email} onPress={() => { setEmail(demoAccounts.admin.email); setPassword(demoAccounts.admin.password); }} />
            <Choice label="Rellenar cliente" selected={email === demoAccounts.client.email} onPress={() => { setEmail(demoAccounts.client.email); setPassword(demoAccounts.client.password); }} />
          </View>
          {error ? <Notice danger>{error}</Notice> : null}
          <Button title="Entrar" onPress={() => void submitLogin()} loading={signingIn} />
        </Card>
      )}
      {!session && message ? <Notice>{message}</Notice> : null}
      {session?.rol === 'Administrador' ? (
        <>
          <SectionTitle>Panel administrador</SectionTitle>
          <Card>
            <View style={commonStyles.row}>
              <SectionTitle>Disponibilidad de la carta</SectionTitle>
              <Text style={styles.counter}>{products.length} productos</Text>
            </View>
            {loadingProducts ? <Notice>Cargando carta…</Notice> : null}
            {error ? <Notice danger>{error}</Notice> : null}
            {!loadingProducts && products.map(product => (
              <View key={product.id} style={styles.productRow}>
                <View style={styles.productInfo}>
                  <Text style={styles.productName}>{product.nombre}</Text>
                  <Text style={styles.productMeta}>{product.categoria} · ${product.precio.toFixed(2)} · {product.disponible ? 'Disponible' : 'Agotado'}</Text>
                </View>
                <Button title={product.disponible ? 'Pausar' : 'Activar'} secondary onPress={() => void toggleAvailability(product)} />
              </View>
            ))}
            <Button title="Actualizar carta" secondary onPress={() => void loadProducts()} loading={loadingProducts} />
          </Card>
          <Card>
            <SectionTitle>Informes</SectionTitle>
            <Field label="Desde (AAAA-MM-DD)" value={reportDates.desde} onChangeText={desde => setReportDates(current => ({ ...current, desde }))} />
            <Field label="Hasta (AAAA-MM-DD)" value={reportDates.hasta} onChangeText={hasta => setReportDates(current => ({ ...current, hasta }))} />
            <View style={styles.reportButtons}>
              <Button title="Ocupación" secondary onPress={() => void loadReport('ocupacion')} loading={loadingReport} />
              <Button title="Ventas" secondary onPress={() => void loadReport('ventas')} loading={loadingReport} />
            </View>
            {reportError ? <Notice danger>{reportError}</Notice> : null}
            {report ? <Text selectable style={styles.report}>{report}</Text> : null}
          </Card>
        </>
      ) : null}
    </Page>
  );
}

const styles = StyleSheet.create({
  accountIcon: { width: 58, height: 58, borderRadius: 20, backgroundColor: colors.forest, alignItems: 'center', justifyContent: 'center' },
  accountInitial: { fontSize: 24, color: colors.gold, fontWeight: '900' },
  email: { color: colors.forest, fontSize: 18, fontWeight: '800' },
  role: { color: colors.muted, fontWeight: '700' },
  quickAccounts: { flexDirection: 'row', flexWrap: 'wrap', gap: 8 },
  counter: { color: colors.muted, fontSize: 12, fontWeight: '700' },
  productRow: { flexDirection: 'row', alignItems: 'center', gap: 9, borderTopWidth: 1, borderTopColor: colors.border, paddingVertical: 9 },
  productInfo: { flex: 1, gap: 3 },
  productName: { color: colors.ink, fontWeight: '800' },
  productMeta: { color: colors.muted, fontSize: 12 },
  reportButtons: { flexDirection: 'row', gap: 9 },
  report: { color: colors.ink, backgroundColor: colors.paper, padding: 12, borderRadius: 12, fontSize: 12, lineHeight: 18, fontFamily: 'monospace' },
});
