import { Stack } from 'expo-router';
import { StatusBar } from 'expo-status-bar';
import { CartProvider } from '@/src/state/CartContext';
import { SessionProvider } from '@/src/state/SessionContext';
import { colors } from '@/src/theme';

export default function RootLayout() {
  return (
    <SessionProvider>
      <CartProvider>
        <StatusBar style="dark" />
        <Stack
          screenOptions={{
            headerStyle: { backgroundColor: colors.paper },
            headerTintColor: colors.forest,
            headerTitleStyle: { fontWeight: '800' },
            contentStyle: { backgroundColor: colors.paper },
          }}>
          <Stack.Screen name="(tabs)" options={{ headerShown: false }} />
          <Stack.Screen name="restaurants/[id]" options={{ title: 'Restaurante' }} />
          <Stack.Screen name="cart" options={{ title: 'Tu pedido' }} />
        </Stack>
      </CartProvider>
    </SessionProvider>
  );
}
