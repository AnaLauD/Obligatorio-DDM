import { useCallback, useEffect, useMemo, useState } from 'react';
import { Pressable, StyleSheet, Text, View } from 'react-native';
import { useRouter } from 'expo-router';
import { Button, Card, Choice, Field, Heading, Notice, Page, SectionTitle, commonStyles } from '@/src/components/ui';
import { api, jsonBody } from '@/src/lib/api';
import { useSession } from '@/src/state/SessionContext';
import { colors } from '@/src/theme';
import type { AvailabilitySlot, Paged, Reservation, Restaurant, Table, TableAvailability } from '@/src/types';

const today = () => {
  const date = new Date();
  const year = date.getFullYear();
  const month = String(date.getMonth() + 1).padStart(2, '0');
  const day = String(date.getDate()).padStart(2, '0');
  return `${year}-${month}-${day}`;
};

export default function ReservationsScreen() {
  const router = useRouter();
  const { session } = useSession();
  const [restaurants, setRestaurants] = useState<Restaurant[]>([]);
  const [restaurantId, setRestaurantId] = useState<number | null>(null);
  const [tables, setTables] = useState<Table[]>([]);
  const [tableId, setTableId] = useState<number | null>(null);
  const [date, setDate] = useState(today());
  const [duration, setDuration] = useState('2');
  const [availability, setAvailability] = useState<TableAvailability | null>(null);
  const [time, setTime] = useState('');
  const [reservations, setReservations] = useState<Reservation[]>([]);
  const [loading, setLoading] = useState(false);
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState('');
  const [message, setMessage] = useState('');

  useEffect(() => {
    api<Restaurant[]>('/api/Restaurantes')
      .then(data => {
        setRestaurants(data);
        setRestaurantId(current => current ?? data[0]?.id ?? null);
      })
      .catch(reason => setError(reason instanceof Error ? reason.message : 'No se pudieron cargar los restaurantes.'));
  }, []);

  const loadTables = useCallback(async () => {
    if (!session || restaurantId === null) return;
    try {
      const result = await api<Paged<Table>>(`/api/Mesas?pagina=1&tamanioPagina=100&restauranteId=${restaurantId}`);
      setTables(result.items.filter(table => !table.inactiva && table.restauranteId === restaurantId));
    } catch (reason) {
      setError(reason instanceof Error ? reason.message : 'No se pudieron cargar las mesas.');
    }
  }, [session, restaurantId]);

  useEffect(() => {
    void loadTables();
    setTableId(null);
    setAvailability(null);
    setTime('');
  }, [loadTables]);

  const loadReservations = useCallback(async () => {
    if (!session?.clienteId) {
      setReservations([]);
      return;
    }
    try {
      const result = await api<Paged<Reservation>>(`/api/Reservas/cliente/${session.clienteId}?pagina=1&tamanioPagina=50`);
      setReservations(result.items);
    } catch (reason) {
      setError(reason instanceof Error ? reason.message : 'No se pudieron cargar tus reservas.');
    }
  }, [session]);

  useEffect(() => {
    void loadReservations();
  }, [loadReservations]);

  const availableSlots = useMemo(
    () => availability?.franjas.filter(slot => slot.disponible) ?? [],
    [availability],
  );

  async function checkAvailability(selectedTableId = tableId, selectedDate = date) {
    if (!selectedTableId) {
      setError('Elegí una mesa primero.');
      return;
    }
    setError('');
    setMessage('');
    setLoading(true);
    try {
      const result = await api<TableAvailability>(
        `/api/Mesas/${selectedTableId}/disponibilidad?fecha=${encodeURIComponent(selectedDate)}`,
      );
      setAvailability(result);
      setTime(result.franjas.find(slot => slot.disponible)?.horaInicio ?? '');
      if (!result.franjas.some(slot => slot.disponible)) setMessage('No hay horarios disponibles para esa fecha.');
    } catch (reason) {
      setError(reason instanceof Error ? reason.message : 'No se pudo consultar la disponibilidad.');
    } finally {
      setLoading(false);
    }
  }

  async function createReservation() {
    if (!session?.clienteId) {
      setError('Iniciá sesión con una cuenta de cliente para reservar.');
      return;
    }
    if (!tableId || !time || !/^\d{4}-\d{2}-\d{2}$/.test(date)) {
      setError('Elegí mesa, fecha válida y un horario disponible.');
      return;
    }
    const hours = Number(duration);
    if (!Number.isInteger(hours) || hours < 1 || hours > 8) {
      setError('La duración debe ser de 1 a 8 horas.');
      return;
    }
    setError('');
    setMessage('');
    setSubmitting(true);
    try {
      const created = await api<Reservation>('/api/Reservas', {
        method: 'POST',
        body: jsonBody({
          clienteId: session.clienteId,
          mesaId: tableId,
          fecha: `${date}T00:00:00`,
          horaInicio: time,
          duracionHoras: hours,
        }),
      });
      setMessage(`Reserva #${created.id} creada. Estado: ${created.estado}.`);
      await loadReservations();
    } catch (reason) {
      setError(reason instanceof Error ? reason.message : 'No se pudo crear la reserva.');
    } finally {
      setSubmitting(false);
    }
  }

  async function updateReservation(id: number, action: 'confirmar-pago' | 'cancelar') {
    setError('');
    setMessage('');
    try {
      await api<Reservation>(`/api/Reservas/${id}/${action}`, {
        method: 'PATCH',
        ...(action === 'cancelar' ? { body: jsonBody({ porcentajeReintegroMenos24Hs: 50 }) } : {}),
      });
      setMessage(action === 'confirmar-pago' ? 'Pago confirmado.' : 'Reserva cancelada.');
      await loadReservations();
    } catch (reason) {
      setError(reason instanceof Error ? reason.message : 'No se pudo actualizar la reserva.');
    }
  }

  return (
    <Page>
      <Heading title="Reservas" subtitle="Elegí restaurante, mesa y un horario disponible." />
      {!session ? (
        <Card>
          <Notice>Iniciá sesión para consultar mesas, disponibilidad y tus reservas.</Notice>
          <Button title="Ir a Perfil" onPress={() => router.push('/(tabs)/perfil')} />
        </Card>
      ) : (
        <>
          <Card>
            <SectionTitle>Nueva reserva</SectionTitle>
            <Text style={styles.label}>Restaurante</Text>
            <View style={styles.choices}>
              {restaurants.map(restaurant => (
                <Choice
                  key={restaurant.id}
                  label={`${restaurant.nombre} · ${restaurant.barrio}`}
                  selected={restaurantId === restaurant.id}
                  onPress={() => setRestaurantId(restaurant.id)}
                />
              ))}
            </View>
            <Field label="Fecha (AAAA-MM-DD)" value={date} onChangeText={value => { setDate(value); setAvailability(null); setTime(''); }} placeholder={today()} />
            <Field label="Duración en horas" value={duration} onChangeText={setDuration} keyboardType="numeric" />
            <Text style={styles.label}>Mesa</Text>
            {tables.length === 0 ? <Notice>No se encontraron mesas activas en este restaurante.</Notice> : null}
            <View style={styles.choices}>
              {tables.map(table => (
                <Choice key={table.id} label={`${table.nombre} · ${table.capacidad} personas`} selected={tableId === table.id} onPress={() => { setTableId(table.id); setAvailability(null); setTime(''); }} />
              ))}
            </View>
            <Button title="Consultar disponibilidad" secondary onPress={() => void checkAvailability()} disabled={!tableId || !/^\d{4}-\d{2}-\d{2}$/.test(date)} loading={loading} />
            {availability ? (
              <>
                <Text style={styles.label}>Horarios disponibles</Text>
                <View style={styles.choices}>
                  {availableSlots.map((slot: AvailabilitySlot) => (
                    <Choice
                      key={slot.horaInicio}
                      label={slot.horaInicio.slice(0, 5)}
                      selected={time === slot.horaInicio}
                      onPress={() => setTime(slot.horaInicio)}
                    />
                  ))}
                </View>
              </>
            ) : null}
            {message ? <Notice>{message}</Notice> : null}
            {error ? <Notice danger>{error}</Notice> : null}
            <Button title="Crear reserva" onPress={() => void createReservation()} loading={submitting} disabled={!tableId || !time} />
          </Card>
          <View style={commonStyles.row}>
            <SectionTitle>Mis reservas</SectionTitle>
            <Pressable onPress={() => void loadReservations()}><Text style={styles.refresh}>Actualizar</Text></Pressable>
          </View>
          {!session.clienteId ? <Notice>Esta cuenta no tiene un cliente asociado.</Notice> : null}
          {session.clienteId && reservations.length === 0 ? <Notice>Aún no tenés reservas.</Notice> : null}
          {reservations.map(reservation => (
            <Card key={reservation.id}>
              <View style={commonStyles.row}>
                <Text style={styles.reservationTitle}>Reserva #{reservation.id}</Text>
                <Text style={styles.status}>{reservation.estado}</Text>
              </View>
              <Text style={styles.reservationMeta}>{reservation.mesaNombre} · {reservation.fecha.slice(0, 10)} · {reservation.horaInicio.slice(0, 5)}</Text>
              <Text style={styles.reservationMeta}>{reservation.duracionHoras} h · Total ${reservation.montoTotal.toFixed(2)}</Text>
              {reservation.estado === 'PendientePago' ? (
                <View style={styles.actions}>
                  <Button title="Confirmar pago" onPress={() => void updateReservation(reservation.id, 'confirmar-pago')} />
                  <Button title="Cancelar" secondary onPress={() => void updateReservation(reservation.id, 'cancelar')} />
                </View>
              ) : reservation.estado === 'Confirmada' ? (
                <Button title="Cancelar reserva" secondary onPress={() => void updateReservation(reservation.id, 'cancelar')} />
              ) : null}
            </Card>
          ))}
        </>
      )}
    </Page>
  );
}

const styles = StyleSheet.create({
  label: { color: colors.ink, fontWeight: '700', fontSize: 13 },
  choices: { flexDirection: 'row', flexWrap: 'wrap', gap: 8 },
  refresh: { color: colors.forestLight, fontWeight: '800' },
  reservationTitle: { color: colors.forest, fontWeight: '800', fontSize: 16 },
  status: { color: colors.forestLight, backgroundColor: colors.cream, paddingHorizontal: 9, paddingVertical: 5, borderRadius: 12, fontWeight: '800', fontSize: 12 },
  reservationMeta: { color: colors.muted, fontSize: 13 },
  actions: { gap: 8, marginTop: 4 },
});
