import { useCallback, useEffect, useState } from 'react';
import { Pressable, StyleSheet, Text, View } from 'react-native';
import { useRouter } from 'expo-router';
import { Button, Card, Heading, Notice, Page, SectionTitle, commonStyles } from '@/src/components/ui';
import { api, jsonBody } from '@/src/lib/api';
import { useSession } from '@/src/state/SessionContext';
import { colors } from '@/src/theme';
import type { Order } from '@/src/types';

const nextState: Record<string, string> = {
  Pendiente: 'Confirmado',
  Confirmado: 'EnPreparacion',
  EnPreparacion: 'Listo',
  Listo: 'Entregado',
};

const stateLabel: Record<string, string> = {
  Pendiente: 'Pendiente',
  Confirmado: 'Confirmado',
  EnPreparacion: 'En preparación',
  Listo: 'Listo',
  Entregado: 'Entregado',
  Cancelado: 'Cancelado',
};

export default function OrdersScreen() {
  const router = useRouter();
  const { session } = useSession();
  const [orders, setOrders] = useState<Order[]>([]);
  const [expanded, setExpanded] = useState<number | null>(null);
  const [detail, setDetail] = useState<Order | null>(null);
  const [loading, setLoading] = useState(false);
  const [busyId, setBusyId] = useState<number | null>(null);
  const [error, setError] = useState('');
  const [message, setMessage] = useState('');

  const loadOrders = useCallback(async () => {
    if (!session) {
      setOrders([]);
      return;
    }
    setLoading(true);
    setError('');
    try {
      const path = session.rol === 'Administrador'
        ? '/api/Pedidos'
        : session.clienteId === null ? null : `/api/Pedidos/cliente/${session.clienteId}`;
      setOrders(path ? await api<Order[]>(path) : []);
    } catch (reason) {
      setError(reason instanceof Error ? reason.message : 'No se pudieron cargar los pedidos.');
    } finally {
      setLoading(false);
    }
  }, [session]);

  useEffect(() => {
    void loadOrders();
  }, [loadOrders]);

  async function showDetails(order: Order) {
    if (expanded === order.id) {
      setExpanded(null);
      setDetail(null);
      return;
    }
    setExpanded(order.id);
    setError('');
    try {
      setDetail(await api<Order>(`/api/Pedidos/${order.id}`));
    } catch (reason) {
      setDetail(null);
      setError(reason instanceof Error ? reason.message : 'No se pudo cargar el detalle del pedido.');
    }
  }

  async function advance(order: Order, estado: string) {
    setBusyId(order.id);
    setError('');
    setMessage('');
    try {
      await api<Order>(`/api/Pedidos/${order.id}/estado`, {
        method: 'PATCH',
        body: jsonBody({ estado }),
      });
      setMessage(`Pedido #${order.id}: ${stateLabel[estado] ?? estado}.`);
      await loadOrders();
    } catch (reason) {
      setError(reason instanceof Error ? reason.message : 'No se pudo avanzar el pedido.');
    } finally {
      setBusyId(null);
    }
  }

  return (
    <Page>
      <Heading title="Pedidos" subtitle={session?.rol === 'Administrador' ? 'Seguimiento y gestión de pedidos.' : 'Seguí el estado de tus pedidos.'} />
      {!session ? (
        <Card>
          <Notice>Iniciá sesión para consultar tus pedidos.</Notice>
          <Button title="Ir a Perfil" onPress={() => router.push('/(tabs)/perfil')} />
        </Card>
      ) : (
        <>
          <View style={commonStyles.row}>
            <SectionTitle>{session.rol === 'Administrador' ? 'Todos los pedidos' : 'Mis pedidos'}</SectionTitle>
            <Pressable onPress={() => void loadOrders()}><Text style={styles.refresh}>Actualizar</Text></Pressable>
          </View>
          {loading ? <Notice>Cargando pedidos…</Notice> : null}
          {error ? <Notice danger>{error}</Notice> : null}
          {message ? <Notice>{message}</Notice> : null}
          {!loading && !error && orders.length === 0 ? <Notice>No hay pedidos para mostrar.</Notice> : null}
          {orders.map(order => {
            const orderDetail = detail?.id === order.id ? detail : null;
            const upcoming = nextState[order.estado];
            return (
              <Card key={order.id}>
                <Pressable onPress={() => void showDetails(order)} accessibilityRole="button">
                  <View style={commonStyles.row}>
                    <Text style={styles.orderTitle}>Pedido #{order.id}</Text>
                    <Text style={styles.status}>{stateLabel[order.estado] ?? order.estado}</Text>
                  </View>
                  <Text style={styles.meta}>{order.restauranteNombre} · {new Date(order.creadoUtc).toLocaleDateString()}</Text>
                  {session.rol === 'Administrador' ? <Text style={styles.meta}>Cliente: {order.clienteNombre}</Text> : null}
                  <View style={commonStyles.row}>
                    <Text style={styles.meta}>{order.mesaId === null ? 'Para retirar' : `Mesa #${order.mesaId}`}</Text>
                    <Text style={styles.total}>${order.total.toFixed(2)}</Text>
                  </View>
                  <Text style={styles.detailLink}>{expanded === order.id ? 'Ocultar detalle' : 'Ver detalle'}</Text>
                </Pressable>
                {expanded === order.id && orderDetail ? (
                  <View style={styles.details}>
                    <Text style={styles.detailTitle}>Productos</Text>
                    {orderDetail.detalles.map(line => (
                      <View key={line.productoMenuId} style={commonStyles.row}>
                        <Text style={styles.meta}>{line.cantidad} × {line.nombreProducto}</Text>
                        <Text style={styles.meta}>${line.subtotal.toFixed(2)}</Text>
                      </View>
                    ))}
                  </View>
                ) : null}
                {session.rol === 'Administrador' && upcoming ? (
                  <Button
                    title={`Avanzar a ${stateLabel[upcoming]}`}
                    onPress={() => void advance(order, upcoming)}
                    loading={busyId === order.id}
                  />
                ) : null}
              </Card>
            );
          })}
        </>
      )}
    </Page>
  );
}

const styles = StyleSheet.create({
  refresh: { color: colors.forestLight, fontWeight: '800' },
  orderTitle: { color: colors.forest, fontWeight: '800', fontSize: 17 },
  status: { color: colors.forestLight, backgroundColor: colors.cream, paddingHorizontal: 9, paddingVertical: 5, borderRadius: 12, fontWeight: '800', fontSize: 12 },
  meta: { color: colors.muted, fontSize: 13 },
  total: { color: colors.forest, fontWeight: '900' },
  detailLink: { color: colors.forestLight, fontWeight: '800', marginTop: 5 },
  details: { borderTopWidth: 1, borderTopColor: colors.border, paddingTop: 10, gap: 8 },
  detailTitle: { color: colors.forest, fontWeight: '800' },
});
