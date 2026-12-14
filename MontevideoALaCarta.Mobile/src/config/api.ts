const configuredUrl = process.env.EXPO_PUBLIC_API_URL?.trim();

// For Expo Go on a physical phone, replace localhost with the PC's LAN IP.
export const API_BASE_URL = (configuredUrl || 'http://localhost:5167').replace(/\/+$/, '');
