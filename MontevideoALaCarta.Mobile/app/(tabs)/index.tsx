import { useCallback, useEffect, useMemo, useState } from 'react';
import { Image, Pressable, StyleSheet, Text, View } from 'react-native';
import { Ionicons } from '@expo/vector-icons';
import { useRouter } from 'expo-router';
import { Button, Card, Choice, Field, Notice, Page, commonStyles } from '@/src/components/ui';
import { RestaurantMark } from '@/src/components/RestaurantMark';
import { api } from '@/src/lib/api';
import { colors } from '@/src/theme';
import type { Restaurant } from '@/src/types';

const neighborhoods = ['Todos', 'Centro', 'Pocitos', 'Cordón'];

export default function ExploreScreen() {
  const router = useRouter();
  const [restaurants, setRestaurants] = useState<Restaurant[]>([]);
  const [search, setSearch] = useState('');
  const [neighborhood, setNeighborhood] = useState('Todos');
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(true);

  const loadRestaurants = useCallback(async () => {
    setLoading(true);
    setError('');
    try {
      setRestaurants(await api<Restaurant[]>('/api/Restaurantes'));
    } catch (reason) {
      setError(reason instanceof Error ? reason.message : 'No se pudieron cargar los restaurantes.');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    void loadRestaurants();
  }, [loadRestaurants]);

  const visibleRestaurants = useMemo(() => restaurants.filter(restaurant => {
    const matchesNeighborhood = neighborhood === 'Todos' || restaurant.barrio.toLowerCase() === neighborhood.toLowerCase();
    const term = search.trim().toLowerCase();
    const matchesSearch = !term || [restaurant.nombre, restaurant.tipoCocina, restaurant.barrio]
      .some(value => value.toLowerCase().includes(term));
    return matchesNeighborhood && matchesSearch;
  }), [restaurants, neighborhood, search]);

  return (
    <Page>
      <View style={styles.hero}>
        <View style={styles.heroTop}>
          <Image source={require('../../assets/images/icon.png')} style={styles.brandMark} />
          <View style={styles.heroCopy}>
            <Text style={styles.eyebrow}>MONTEVIDEO, A TU MESA</Text>
            <Text style={styles.heroTitle}>Montevideo a la Carta</Text>
          </View>
        </View>
        <View style={styles.heroBottom}>
          <Text style={styles.heroSubtitle}>Descubrí sabores, mesas y lugares para volver.</Text>
          <View style={styles.cityBadge}>
            <Ionicons name="location" size={14} color={colors.gold} />
            <Text style={styles.cityText}>Montevideo</Text>
          </View>
        </View>
      </View>
      <Field label="¿Qué te gustaría comer?" value={search} onChangeText={setSearch} placeholder="Restaurante, cocina o barrio" />
      <View style={styles.choices}>
        {neighborhoods.map(item => (
          <Choice key={item} label={item} selected={neighborhood === item} onPress={() => setNeighborhood(item)} />
        ))}
      </View>
      <View style={commonStyles.row}>
        <Text style={styles.sectionTitle}>Restaurantes</Text>
        <Text style={styles.count}>{visibleRestaurants.length} lugares</Text>
      </View>
      {loading ? <Notice>Cargando restaurantes…</Notice> : null}
      {error ? <Notice danger>{error}</Notice> : null}
      {error ? <Button title="Reintentar" secondary onPress={() => void loadRestaurants()} /> : null}
      {!loading && !error && visibleRestaurants.length === 0 ? <Notice>No encontramos restaurantes con esos filtros.</Notice> : null}
      {visibleRestaurants.map(restaurant => (
        <Pressable
          key={restaurant.id}
          accessibilityRole="button"
          onPress={() => router.push({ pathname: '/restaurants/[id]', params: { id: String(restaurant.id) } })}>
          <Card style={styles.restaurantCard}>
            <RestaurantMark cuisine={restaurant.tipoCocina} />
            <View style={styles.restaurantInfo}>
              <Text style={styles.restaurantName}>{restaurant.nombre}</Text>
              <View style={styles.metaRow}>
                <Ionicons name="restaurant-outline" size={13} color={colors.forestLight} />
                <Text style={styles.meta}>{restaurant.tipoCocina}</Text>
              </View>
              <View style={styles.metaRow}>
                <Ionicons name="location-outline" size={13} color={colors.muted} />
                <Text style={styles.address}>{restaurant.barrio} · {restaurant.direccion}</Text>
              </View>
            </View>
            <Ionicons name="chevron-forward" size={20} color={colors.gold} />
          </Card>
        </Pressable>
      ))}
    </Page>
  );
}

const styles = StyleSheet.create({
  hero: { backgroundColor: colors.forest, borderRadius: 24, padding: 20, gap: 16, marginBottom: 2, overflow: 'hidden' },
  heroTop: { flexDirection: 'row', alignItems: 'center', gap: 14 },
  brandMark: { width: 58, height: 58, borderRadius: 18, borderWidth: 1, borderColor: colors.forestLight },
  heroCopy: { flex: 1, gap: 5 },
  eyebrow: { color: colors.goldLight, fontSize: 10, letterSpacing: 1.8, fontWeight: '900' },
  heroTitle: { color: colors.cream, fontSize: 23, lineHeight: 28, fontWeight: '900', letterSpacing: -0.5 },
  heroBottom: { flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', gap: 8 },
  heroSubtitle: { color: colors.sage, flex: 1, fontSize: 13, lineHeight: 18 },
  cityBadge: { backgroundColor: colors.forestLight, borderRadius: 20, paddingHorizontal: 10, paddingVertical: 7, flexDirection: 'row', alignItems: 'center', gap: 4 },
  cityText: { color: colors.cream, fontSize: 11, fontWeight: '800' },
  choices: { flexDirection: 'row', flexWrap: 'wrap', gap: 8 },
  sectionTitle: { color: colors.forest, fontSize: 19, fontWeight: '800' },
  count: { color: colors.muted, fontSize: 13, fontWeight: '600' },
  restaurantCard: { flexDirection: 'row', alignItems: 'center', padding: 14, gap: 12 },
  restaurantInfo: { flex: 1, gap: 5 },
  restaurantName: { color: colors.forest, fontSize: 17, fontWeight: '800' },
  meta: { color: colors.forestLight, fontSize: 13, fontWeight: '700' },
  metaRow: { flexDirection: 'row', alignItems: 'center', gap: 5 },
  address: { color: colors.muted, fontSize: 12, flexShrink: 1 },
});
