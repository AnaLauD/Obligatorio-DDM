# Montevideo a la Carta Mobile

App Expo con React Native, TypeScript y Expo Router. Consume la API en `../MontevideoALaCarta/MontevideoALaCarta.WebApi`.

## Requisitos

- Node.js y npm.
- API .NET 8 configurada con SQL Server y los secretos locales `ConnectionStrings:sqlserver` y `Jwt:Key`.
- Expo Go para probar en un teléfono, o un emulador Android.

## Ejecutar

Desde esta carpeta:

```powershell
Copy-Item .env.example .env
npm install
npm run start
```

La URL predeterminada es `http://localhost:5167`.

- **Mismo equipo / web:** `http://localhost:5167`.
- **Emulador Android:** establece `EXPO_PUBLIC_API_URL=http://10.0.2.2:5167` en `.env`.
- **Teléfono físico con Expo Go:** configura `EXPO_PUBLIC_API_URL=http://<IP-LAN-DE-LA-PC>:5167`, por ejemplo `http://192.168.1.20:5167`. El teléfono y la PC deben estar en la misma red.

Para que la API acepte conexiones desde otro dispositivo, ejecuta desde la raíz del repositorio:

```powershell
dotnet run --project MontevideoALaCarta\MontevideoALaCarta.WebApi --launch-profile expo-mobile
```

Ese perfil escucha en `0.0.0.0:5167` solo en Development. Si Windows Firewall lo solicita, permite el acceso privado al puerto 5167. Cambiar `.env` requiere reiniciar Expo para que tome la nueva URL.

## Funcionalidades

- Explorar restaurantes, buscar por nombre/cocina y filtrar por barrio.
- Consultar cartas y armar un carrito para retirar o pedir en una mesa.
- Iniciar/cerrar sesión con almacenamiento seguro en iOS/Android.
- Consultar disponibilidad, crear y gestionar reservas.
- Ver pedidos y detalle; avanzar sus estados desde el panel administrador.
- Gestionar disponibilidad de productos y consultar informes de ocupación y ventas.

Los accesos rápidos de prueba están en Perfil:

| Rol | Email | Contraseña |
|---|---|---|
| Administrador | `admin@montevideoalacarta.uy` | `Admin123!` |
| Cliente | `mateo.silva@cliente.com` | `Cliente123!` |
