import { useEffect, useState } from 'react';
import { Alert, Pressable, StyleSheet, Text, View } from 'react-native';
import { useRouter } from 'expo-router';
import { Button, Card, Choice, Heading, Notice, Page, SectionTitle, commonStyles } from '@/src/components/ui';
import { api, jsonBody } from '@/src/lib/api';
import { useCart } from '@/src/state/CartContext';
import { useSession } from '@/src/state/SessionContext';
import { colors } from '@/src/theme';
import type { Order, Table } from '@/src/types';

export default function CartScreen() {
  const router = useRouter();
  const cart = useCart();
  const { session } = useSession();
  const [mode, setMode] = useState<'retiro' | 'mesa'>('retiro');
  const [tables, setTables] = useState<Table[]>([]);
  const [tableId, setTableId] = useState<number | null>(null);
  const [loadingTables, setLoadingTables] = useState(false);
  const [submitting, setSubmitting] = useState(false);
  const [notice, setNotice] = useState('');
  const [error, setError] = useState('');

  useEffect(() => {
    if (mode !== 'mesa' || !session || cart.restauranteId === null) return;
    let active = true;
    setLoadingTables(true);
    api<{ items: Table[] }>(`/api/Mesas?pagina=1&tamanioPagina=100&restauranteId=${cart.restauranteId}`)
      .then(result => {
        if (!active) return;
        const available = result.items.filter(table => !table.inactiva && table.restauranteId === cart.restauranteId);
        setTables(available);
        setTableId(current => available.some(table => table.id === current) ? current : null);
      })
      .catch(reason => {
        if (active) setError(reason instanceof Error ? reason.message : 'No se pudieron cargar las mesas.');
      })
      .finally(() => { if (active) setLoadingTables(false); });
    return () => { active = false; };
  }, [mode, session, cart.restauranteId]);

  async function submitOrder() {
    if (!session) {
      Alert.alert('Iniciá sesión', 'Necesitás una cuenta para confirmar el pedido.');
      router.push('/(tabs)/perfil');
      return;
    }
    if (session.clienteId === null) {
      setError('La cuenta no tiene un cliente asociado para crear pedidos.');
      return;
    }
    if (!cart.items.length || cart.restauranteId === null) {
      setError('Agregá productos antes de confirmar el pedido.');
      return;
    }
    if (mode === 'mesa' && tableId === null) {
      setError('Elegí una mesa para continuar.');
      return;
    }

    setSubmitting(true);
    setError('');
    try {
      const created = await api<Order>('/api/Pedidos', {
        method: 'POST',
        body: jsonBody({
          clienteId: session.clienteId,
          restauranteId: cart.restauranteId,
          mesaId: mode === 'mesa' ? tableId : null,
          productos: cart.items.map(item => ({ productoMenuId: item.producto.id, cantidad: item.cantidad })),
        }),
      });
      cart.clear();
      setNotice(`Pedido #${created.id} creado. Estado: ${created.estado}.`);
    } catch (reason) {
      setError(reason instanceof Error ? reason.message : 'No se pudo crear el pedido.');
    } finally {
      setSubmitting(false);
    }
  }

  return (
    <Page>
      <Heading title="Tu carrito" subtitle={cart.items.length ? 'Revisá tu pedido antes de confirmarlo.' : 'Todavía no agregaste productos.'} />
      {cart.items.length === 0 ? (
        <Card>
          <Notice>{notice || 'Explorá los restaurantes y elegí algo rico para empezar.'}</Notice>
          <Button title="Explorar restaurantes" onPress={() => router.replace('/')} />
        </Card>
      ) : (
        <>
          <Card>
            <SectionTitle>Productos</SectionTitle>
            {cart.items.map(item => (
              <View key={item.producto.id} style={styles.line}>
                <View style={styles.lineInfo}>
                  <Text style={styles.name}>{item.producto.nombre}</Text>
                  <Text style={styles.meta}>{item.cantidad} × ${item.producto.precio.toFixed(2)}</Text>
                </View>
                <View style={styles.quantity}>
                  <Pressable onPress={() => cart.decrement(item.producto.id)} style={styles.quantityButton}><Text style={styles.quantityText}>−</Text></Pressable>
                  <Text style={styles.count}>{item.cantidad}</Text>
                  <Pressable onPress={() => cart.add(item.producto)} style={styles.quantityButton}><Text style={styles.quantityText}>+</Text></Pressable>
                </View>
              </View>
            ))}
            <View style={styles.totalRow}><Text style={styles.totalLabel}>Total</Text><Text style={styles.total}>${cart.total.toFixed(2)}</Text></View>
          </Card>
          <Card>
            <SectionTitle>¿Cómo lo disfrutás?</SectionTitle>
            <View style={commonStyles.row}>
              <Choice label="Para retirar" selected={mode === 'retiro'} onPress={() => setMode('retiro')} />
              <Choice label="En una mesa" selected={mode === 'mesa'} onPress={() => setMode('mesa')} />
            </View>
            {mode === 'mesa' ? (
              <>
                {loadingTables ? <Notice>Cargando mesas…</Notice> : null}
                {!loadingTables && tables.length === 0 ? <Notice>No hay mesas activas disponibles para este restaurante.</Notice> : null}
                <View style={styles.tableChoices}>
                  {tables.map(table => (
                    <Choice
                      key={table.id}
                      label={`${table.nombre} · ${table.capacidad} personas`}
                      selected={tableId === table.id}
                      onPress={() => setTableId(table.id)}
                    />
                  ))}
                </View>
              </>
            ) : null}
          </Card>
          {!session ? <Notice>Para confirmar tu pedido, iniciá sesión desde Perfil.</Notice> : null}
          {notice ? <Notice>{notice}</Notice> : null}
          {error ? <Notice danger>{error}</Notice> : null}
          <Button title="Confirmar pedido" onPress={() => void submitOrder()} loading={submitting} />
          <Button title="Vaciar carrito" secondary onPress={() => { cart.clear(); setNotice(''); setError(''); }} />
        </>
      )}
    </Page>
  );
}

const styles = StyleSheet.create({
  line: { flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', borderBottomWidth: 1, borderBottomColor: colors.border, paddingVertical: 10, gap: 10 },
  lineInfo: { flex: 1, gap: 3 },
  name: { color: colors.ink, fontWeight: '800' },
  meta: { color: colors.muted, fontSize: 13 },
  quantity: { flexDirection: 'row', alignItems: 'center', gap: 10 },
  quantityButton: { width: 30, height: 30, backgroundColor: colors.cream, borderRadius: 10, alignItems: 'center', justifyContent: 'center' },
  quantityText: { color: colors.forest, fontSize: 20, fontWeight: '800', lineHeight: 23 },
  count: { color: colors.ink, fontWeight: '800' },
  totalRow: { flexDirection: 'row', justifyContent: 'space-between', paddingTop: 7 },
  totalLabel: { color: colors.ink, fontWeight: '700' },
  total: { color: colors.forest, fontSize: 18, fontWeight: '900' },
  tableChoices: { gap: 8 },
});
