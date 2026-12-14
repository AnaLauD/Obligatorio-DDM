export type UserRole = 'Administrador' | 'Cliente';

export interface AuthResponse {
  token: string;
  email: string;
  rol: UserRole;
  clienteId: number | null;
}

export interface Restaurant {
  id: number;
  nombre: string;
  tipoCocina: string;
  barrio: string;
  direccion: string;
  activo: boolean;
}

export interface MenuProduct {
  id: number;
  restauranteId: number;
  nombre: string;
  categoria: string;
  descripcion: string | null;
  precio: number;
  disponible: boolean;
}

export interface Table {
  id: number;
  nombre: string;
  capacidad: number;
  inactiva: boolean;
  consumoMinimoPorHora: number;
  restauranteId: number | null;
}

export interface AvailabilitySlot {
  horaInicio: string;
  horaFin: string;
  disponible: boolean;
  motivoNoDisponible: string | null;
}

export interface TableAvailability {
  mesaId: number;
  mesaNombre: string;
  fecha: string;
  inactiva: boolean;
  franjas: AvailabilitySlot[];
}

export interface Reservation {
  id: number;
  fecha: string;
  horaInicio: string;
  duracionHoras: number;
  montoTotal: number;
  montoReintegrado: number;
  estado: string;
  clienteId: number;
  clienteNombre: string;
  mesaId: number;
  mesaNombre: string;
}

export interface OrderLine {
  productoMenuId: number;
  nombreProducto: string;
  precioUnitario: number;
  cantidad: number;
  subtotal: number;
}

export interface Order {
  id: number;
  clienteId: number;
  clienteNombre: string;
  restauranteId: number;
  restauranteNombre: string;
  mesaId: number | null;
  creadoUtc: string;
  estado: string;
  total: number;
  detalles: OrderLine[];
}

export interface Paged<T> {
  items: T[];
  paginaActual: number;
  tamanioPagina: number;
  totalRegistros: number;
  totalPaginas: number;
}
