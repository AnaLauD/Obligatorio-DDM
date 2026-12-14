# Montevideo a la Carta

![Marca de Montevideo a la Carta](MontevideoALaCarta/MontevideoALaCarta.WebApi/wwwroot/brand.svg)

API REST académica para descubrir y administrar restaurantes de Montevideo, sus mesas, cartas, reservas y pedidos. Los restaurantes y productos de ejemplo son ficticios.

- **Carrera:** Analista Programador — Tecnológico CTC Salto
- **Asignatura:** Diseño y Desarrollo de Aplicaciones — Obligatorio 2026
- **Integrantes:** completar con los integrantes del equipo
- **Tecnología:** C# / .NET 8, ASP.NET Core Web API, Entity Framework Core y SQL Server

## Alcance

La API permite:

- Consultar restaurantes de distintos barrios y sus menús.
- Administrar restaurantes, productos del menú y disponibilidad de mesas.
- Consultar horarios disponibles y reservar mesas combinables.
- Gestionar clientes, categorías de fidelidad y reservas con confirmación, cancelación y reintegro.
- Crear pedidos para consumir en el local o retirar, con detalle, total y seguimiento de estado.
- Generar informes de ocupación y reservas en tabla o CSV.
- Autenticar usuarios mediante JWT y restringir operaciones administrativas por rol.

No se integran pasarelas de pago reales ni plataformas de delivery. Las confirmaciones de pago y los canales de notificación son simulados.

## Arquitectura y patrones

La solución `MontevideoALaCarta/MontevideoALaCarta.sln` conserva la Arquitectura Onion:

| Proyecto | Responsabilidad |
|---|---|
| `MontevideoALaCarta.Domain` | Entidades, invariantes, enums, excepciones y contratos de repositorio. |
| `MontevideoALaCarta.DomainServices` | Cálculo de precios y reglas del dominio. |
| `MontevideoALaCarta.Application` | Casos de uso, DTOs, notificaciones e informes. |
| `MontevideoALaCarta.Infrastructure` | EF Core, SQL Server, migraciones, repositorios, JWT y datos iniciales. |
| `MontevideoALaCarta.WebApi` | Controladores REST, autenticación, autorización, Swagger y archivos estáticos de marca. |
| `MontevideoALaCarta.Tests` | Pruebas con xUnit, Moq y EF Core InMemory. |

Patrones aplicados:

- **Composite:** una mesa puede componerse de mesas que se unen; las reservas y la disponibilidad consideran la jerarquía.
- **Strategy y pipeline:** reglas intercambiables calculan el importe asociado a una reserva, incluyendo demanda, categoría del cliente y promociones.
- **Observer:** los cambios de reservas notifican a canales simulados de log, email y WhatsApp.
- **Template Method:** los informes comparten el proceso de agrupación y totalización, con salidas de tabla o CSV.
- **Repository y Unit of Work:** encapsulan consultas y coordinan commits.

## Modelo de datos

La base incluye restaurantes, mesas, clientes, usuarios, reservas, productos de menú, pedidos y detalles de pedido. Cada pedido conserva el nombre y precio de los productos al momento de crearse, calcula su total a partir de las cantidades y permite avanzar por los estados `Pendiente`, `Confirmado`, `EnPreparacion`, `Listo` y `Entregado` (o cancelarse antes de iniciar la preparación).

`DbInitializer` aplica las migraciones al iniciar y carga datos ficticios únicamente cuando las tablas correspondientes están vacías. La migración inicial se encuentra en `MontevideoALaCarta/MontevideoALaCarta.Infrastructure/Migrations`.

## Requisitos

- .NET SDK 8.0 o superior.
- SQL Server o SQL Server LocalDB.
- (Opcional) herramienta global `dotnet-ef` 8 para generar migraciones.

## Ejecución local

Desde la carpeta del repositorio:

```powershell
cd MontevideoALaCarta\MontevideoALaCarta.WebApi
dotnet user-secrets set "ConnectionStrings:sqlserver" "Server=(localdb)\mssqllocaldb;Database=MontevideoALaCartaDb;Trusted_Connection=True;TrustServerCertificate=True;"
dotnet user-secrets set "Jwt:Key" "ClaveLocalMontevideoALaCartaDeAlMenos32Caracteres!"
cd ..\..
dotnet run --project MontevideoALaCarta\MontevideoALaCarta.WebApi
```

Los secretos se guardan fuera del repositorio. En producción, configurar `ConnectionStrings__sqlserver`, `Jwt__Key`, `Jwt__Issuer` y `Jwt__Audience` como variables de entorno; no reutilizar la clave de ejemplo.

- Swagger (Development): `https://localhost:7081/swagger`
- Health check: `https://localhost:7081/health`
- Marca SVG: `https://localhost:7081/brand.svg`

### Usuarios y datos de prueba

| Rol | Email | Contraseña |
|---|---|---|
| Administrador | `admin@montevideoalacarta.uy` | `Admin123!` |
| Cliente | `mateo.silva@cliente.com` | `Cliente123!` |

Los datos iniciales incluyen restaurantes ficticios en Centro, Pocitos y Cordón, ejemplos de menús, mesas, una reserva y un pedido. Los IDs se asignan al crear la base; consultar las respuestas de la API antes de usarlos.

## Aplicación móvil

El cliente Expo (React Native, TypeScript y Expo Router) está en [MontevideoALaCarta.Mobile](MontevideoALaCarta.Mobile/README.md).

### Ejecutar y probar con Expo Go

1. Inicia la API en una terminal desde la raíz del repositorio:

   ```powershell
   dotnet run --project MontevideoALaCarta\MontevideoALaCarta.WebApi --launch-profile expo-mobile
   ```

2. En otra terminal, prepara la URL y arranca Expo:

   ```powershell
   cd MontevideoALaCarta.Mobile
   Copy-Item .env.example .env
   npx expo start
   ```

3. Instala **Expo Go** en el teléfono, conecta el teléfono y la PC a la misma red Wi-Fi y escanea el QR que muestra Expo. En Android se escanea desde Expo Go; en iOS, desde la cámara o Expo Go.

Para un teléfono físico, edita `.env` y reemplaza `localhost` por la IP local de la PC, por ejemplo `EXPO_PUBLIC_API_URL=http://192.168.1.20:5167`. Para el emulador Android usa `EXPO_PUBLIC_API_URL=http://10.0.2.2:5167`. Reinicia Expo después de cambiar la URL. El perfil `expo-mobile` escucha en `0.0.0.0:5167`; permite ese puerto en Windows Firewall si lo solicita.

## Endpoints principales

Todos los endpoints requieren `Authorization: Bearer <token>` salvo `/health`, login y las consultas públicas de restaurantes y menús.

| Recurso | Método y ruta | Acceso |
|---|---|---|
| Salud | `GET /health` | Público |
| Autenticación | `POST /api/Auth/login` | Público |
| Autenticación | `POST /api/Auth/registrar` | Administrador |
| Restaurantes | `GET /api/Restaurantes`, `GET /api/Restaurantes/{id}` | Público |
| Restaurantes | `POST /api/Restaurantes`, `PATCH /api/Restaurantes/{id}/estado?activo=...` | Administrador |
| Menú | `GET /api/restaurantes/{restauranteId}/menu` | Público |
| Menú | `POST /api/restaurantes/{restauranteId}/menu`, `PATCH /api/menu/productos/{id}/disponibilidad` | Administrador |
| Mesas | `GET /api/Mesas`, `GET /api/Mesas/{id}`, `GET /api/Mesas/{id}/disponibilidad?fecha=YYYY-MM-DD` | Autenticado |
| Mesas | `POST /api/Mesas`, `PATCH /api/Mesas/{id}/estado?inactiva=...` | Administrador |
| Clientes | `GET /api/Clientes`, `POST /api/Clientes`, cambios de categoría/bloqueo | Administrador |
| Reservas | `POST /api/Reservas`, `GET /api/Reservas/{id}`, `GET /api/Reservas/cliente/{clienteId}` | Administrador o dueño |
| Reservas | `PATCH /api/Reservas/{id}/confirmar-pago`, `PATCH /api/Reservas/{id}/cancelar` | Administrador o dueño |
| Reservas | `PATCH /api/Reservas/{id}/finalizar` | Administrador |
| Pedidos | `POST /api/Pedidos`, `GET /api/Pedidos/{id}`, `GET /api/Pedidos/cliente/{clienteId}` | Administrador o dueño |
| Pedidos | `GET /api/Pedidos?estado=...`, `PATCH /api/Pedidos/{id}/estado` | Administrador |
| Informes | `GET /api/Informes/ocupacion?desde=...&hasta=...&formato=tabla\|csv` | Administrador |
| Informes | `GET /api/Informes/ventas?desde=...&hasta=...&formato=tabla\|csv` | Administrador |

Ejemplo de creación de pedido:

```json
{
  "clienteId": 2,
  "restauranteId": 1,
  "mesaId": null,
  "productos": [
    { "productoMenuId": 1, "cantidad": 2 },
    { "productoMenuId": 3, "cantidad": 1 }
  ]
}
```

## Pruebas

Desde la carpeta del repositorio:

```powershell
dotnet test MontevideoALaCarta\MontevideoALaCarta.sln
```

La suite cubre reglas de dominio, servicios y persistencia con xUnit, Moq y EF Core InMemory.

## Migraciones

Para crear migraciones futuras, instalar `dotnet-ef` 8 y ejecutar desde la carpeta del repositorio:

```powershell
dotnet tool install --global dotnet-ef --version 8.0.34
dotnet ef migrations add NombreMigracion `
  --project MontevideoALaCarta\MontevideoALaCarta.Infrastructure\MontevideoALaCarta.Infrastructure.csproj `
  --startup-project MontevideoALaCarta\MontevideoALaCarta.WebApi\MontevideoALaCarta.WebApi.csproj
```

## Uso de IA

El uso de herramientas de IA para esta transformación está documentado en [IA.md](IA.md). Completar los datos del equipo y revisar los requisitos de entrega antes de presentar el obligatorio.
