import { useEffect, useMemo, useState } from 'react';
import { Alert, Pressable, StyleSheet, Text, View } from 'react-native';
import { Ionicons } from '@expo/vector-icons';
import { useLocalSearchParams, useRouter } from 'expo-router';
import { Button, Card, Notice, Page, SectionTitle, commonStyles } from '@/src/components/ui';
import { RestaurantMark } from '@/src/components/RestaurantMark';
import { api } from '@/src/lib/api';
import { useCart } from '@/src/state/CartContext';
import { colors } from '@/src/theme';
import type { MenuProduct, Restaurant } from '@/src/types';

export default function RestaurantScreen() {
  const { id } = useLocalSearchParams<{ id: string }>();
  const router = useRouter();
  const cart = useCart();
  const [restaurant, setRestaurant] = useState<Restaurant | null>(null);
  const [menu, setMenu] = useState<MenuProduct[]>([]);
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    let active = true;
    setLoading(true);
    setError('');
    Promise.all([
      api<Restaurant>(`/api/Restaurantes/${id}`),
      api<MenuProduct[]>(`/api/restaurantes/${id}/menu`),
    ]).then(([restaurantData, menuData]) => {
      if (!active) return;
      setRestaurant(restaurantData);
      setMenu(menuData);
    }).catch(reason => {
      if (active) setError(reason instanceof Error ? reason.message : 'No se pudo cargar el restaurante.');
    }).finally(() => {
      if (active) setLoading(false);
    });
    return () => { active = false; };
  }, [id]);

  const categories = useMemo(() => [...new Set(menu.map(product => product.categoria))], [menu]);

  function addProduct(product: MenuProduct) {
    if (cart.restauranteId && cart.restauranteId !== product.restauranteId) {
      Alert.alert('Tu carrito ya tiene otro restaurante', 'Vacía el carrito antes de agregar productos de otro lugar.');
      return;
    }
    cart.add(product);
  }

  return (
    <Page>
      <View style={styles.hero}>
        <RestaurantMark cuisine={restaurant?.tipoCocina ?? ''} size={58} />
        <View style={styles.heroText}>
          <Text style={styles.barrio}>{restaurant?.barrio ?? 'MONTEVIDEO'}</Text>
          <Text style={styles.restaurantName}>{restaurant?.nombre ?? 'Carta del restaurante'}</Text>
          {restaurant ? <Text style={styles.restaurantDescription}>{restaurant.tipoCocina} · {restaurant.direccion}</Text> : null}
        </View>
      </View>
      <View style={commonStyles.row}>
        <SectionTitle>La carta</SectionTitle>
        <Pressable onPress={() => router.push('/cart')} style={styles.cartButton}>
          <Ionicons name="bag-handle-outline" size={18} color={colors.forest} />
          <Text style={styles.cartText}>Carrito ({cart.count})</Text>
        </Pressable>
      </View>
      {loading ? <Notice>Cargando carta…</Notice> : null}
      {error ? <Notice danger>{error}</Notice> : null}
      {!loading && !error && menu.length === 0 ? <Notice>Este restaurante todavía no tiene productos disponibles.</Notice> : null}
      {categories.map(category => (
        <View key={category} style={styles.category}>
          <Text style={styles.categoryTitle}>{category}</Text>
          {menu.filter(product => product.categoria === category).map(product => (
            <Card key={product.id} style={styles.product}>
              <View style={styles.productInfo}>
                <Text style={styles.productName}>{product.nombre}</Text>
                {product.descripcion ? <Text style={styles.description}>{product.descripcion}</Text> : null}
                <Text style={styles.price}>${product.precio.toFixed(2)}</Text>
              </View>
              <Button title="Agregar" onPress={() => addProduct(product)} />
            </Card>
          ))}
        </View>
      ))}
      {error ? <Button title="Volver a intentar" secondary onPress={() => router.replace('/')} /> : null}
    </Page>
  );
}

const styles = StyleSheet.create({
  hero: { flexDirection: 'row', alignItems: 'center', gap: 14, backgroundColor: colors.forest, padding: 18, borderRadius: 22 },
  heroText: { flex: 1, gap: 4 },
  barrio: { fontSize: 10, fontWeight: '900', letterSpacing: 1.4, color: colors.goldLight },
  restaurantName: { color: colors.cream, fontSize: 22, lineHeight: 27, fontWeight: '900' },
  restaurantDescription: { color: colors.sage, fontSize: 12, lineHeight: 17 },
  cartButton: { backgroundColor: colors.sage, borderRadius: 18, paddingHorizontal: 12, paddingVertical: 9, flexDirection: 'row', alignItems: 'center', gap: 6 },
  cartText: { color: colors.forest, fontWeight: '800', fontSize: 13 },
  category: { gap: 10 },
  categoryTitle: { color: colors.forest, fontSize: 18, fontWeight: '800' },
  product: { flexDirection: 'row', justifyContent: 'space-between', alignItems: 'center' },
  productInfo: { flex: 1, gap: 4, paddingRight: 10 },
  productName: { color: colors.ink, fontWeight: '800', fontSize: 16 },
  description: { color: colors.muted, fontSize: 13, lineHeight: 18 },
  price: { color: colors.forestLight, fontWeight: '800', marginTop: 2 },
});
