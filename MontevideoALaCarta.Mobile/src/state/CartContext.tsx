import { createContext, useContext, useMemo, useState, type ReactNode } from 'react';
import type { MenuProduct } from '@/src/types';

export interface CartItem {
  producto: MenuProduct;
  cantidad: number;
}

interface CartContextValue {
  restauranteId: number | null;
  items: CartItem[];
  count: number;
  total: number;
  add: (producto: MenuProduct) => void;
  decrement: (productoId: number) => void;
  clear: () => void;
}

const CartContext = createContext<CartContextValue | null>(null);

export function CartProvider({ children }: { children: ReactNode }) {
  const [items, setItems] = useState<CartItem[]>([]);
  const restauranteId = items[0]?.producto.restauranteId ?? null;

  const value = useMemo<CartContextValue>(() => ({
    restauranteId,
    items,
    count: items.reduce((sum, item) => sum + item.cantidad, 0),
    total: items.reduce((sum, item) => sum + item.producto.precio * item.cantidad, 0),
    add(producto) {
      setItems(current => {
        if (current.length && current[0].producto.restauranteId !== producto.restauranteId) return current;
        const existing = current.find(item => item.producto.id === producto.id);
        if (existing) {
          return current.map(item => item.producto.id === producto.id
            ? { ...item, cantidad: item.cantidad + 1 }
            : item);
        }
        return [...current, { producto, cantidad: 1 }];
      });
    },
    decrement(productoId) {
      setItems(current => current
        .map(item => item.producto.id === productoId ? { ...item, cantidad: item.cantidad - 1 } : item)
        .filter(item => item.cantidad > 0));
    },
    clear() {
      setItems([]);
    },
  }), [items, restauranteId]);

  return <CartContext.Provider value={value}>{children}</CartContext.Provider>;
}

export function useCart() {
  const context = useContext(CartContext);
  if (!context) throw new Error('useCart debe utilizarse dentro de CartProvider');
  return context;
}
