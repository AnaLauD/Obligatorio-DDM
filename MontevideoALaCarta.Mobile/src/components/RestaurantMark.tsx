import type { ComponentProps } from 'react';
import { Ionicons } from '@expo/vector-icons';
import { StyleSheet, View } from 'react-native';
import { colors } from '@/src/theme';

type IconName = ComponentProps<typeof Ionicons>['name'];

function iconForCuisine(cuisine: string): IconName {
  const normalized = cuisine.toLocaleLowerCase();
  if (/parrilla|asado|carne|criolla/.test(normalized)) return 'flame-outline';
  if (/pizza|pasta|masa/.test(normalized)) return 'pizza-outline';
  if (/vegetar|vegano|verde/.test(normalized)) return 'leaf-outline';
  if (/mar|pescado|sushi/.test(normalized)) return 'fish-outline';
  if (/cafe|cafeter|postre|panader/.test(normalized)) return 'cafe-outline';
  return 'restaurant-outline';
}

export function RestaurantMark({ cuisine, size = 48 }: { cuisine: string; size?: number }) {
  return (
    <View style={[styles.tile, { width: size, height: size, borderRadius: size * 0.32 }]}>
      <Ionicons name={iconForCuisine(cuisine)} size={size * 0.48} color={colors.gold} />
    </View>
  );
}

const styles = StyleSheet.create({
  tile: {
    alignItems: 'center',
    justifyContent: 'center',
    backgroundColor: colors.forest,
    borderWidth: 1,
    borderColor: colors.forestLight,
  },
});
