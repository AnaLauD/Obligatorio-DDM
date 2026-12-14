using MontevideoALaCarta.Application.Abstracciones;
using MontevideoALaCarta.Domain.Entities;
using MontevideoALaCarta.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace MontevideoALaCarta.Infrastructure.BaseDeDatos
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(AppDbContext context, IEncriptadorPassword encriptador)
        {
            await context.Database.MigrateAsync();
            await SeedRestaurantes(context);
            await SeedMesas(context);
            await SeedClientesYUsuarios(context, encriptador);
            await SeedMenu(context);
            await SeedReservas(context);
            await SeedPedidos(context);
        }

        private static async Task SeedRestaurantes(AppDbContext context)
        {
            if (await context.Restaurantes.AnyAsync())
                return;

            await context.Restaurantes.AddRangeAsync(
                new Restaurante("La Esquina Criolla", "Parrilla y cocina uruguaya", "Centro", "Av. 18 de Julio 1240"),
                new Restaurante("Verde y Grano", "Vegetariana", "Pocitos", "Bulevar España 2870"),
                new Restaurante("Masa Sur", "Pizza y pastas", "Cordón", "Canelones 1785"));
            await context.SaveChangesAsync();
        }

        private static async Task SeedMesas(AppDbContext context)
        {
            if (await context.Mesas.AnyAsync())
                return;

            var restaurantes = await context.Restaurantes.OrderBy(r => r.Id).ToListAsync();
            var principal = new Mesa("Salón principal", 8, 450m, restaurantes[0].Id);
            var salonIzquierdo = new Mesa("Salón - mesa izquierda", 4, 250m, restaurantes[0].Id);
            var salonDerecho = new Mesa("Salón - mesa derecha", 4, 250m, restaurantes[0].Id);
            principal.AgregarSubMesa(salonIzquierdo);
            principal.AgregarSubMesa(salonDerecho);

            var terraza = new Mesa("Terraza 1", 4, 300m, restaurantes[0].Id);
            var pocitos = new Mesa("Ventanal", 2, 200m, restaurantes[1].Id);
            var cordon = new Mesa("Patio", 6, 350m, restaurantes[2].Id);
            cordon.PonerInactiva();

            await context.Mesas.AddRangeAsync(principal, terraza, pocitos, cordon);
            await context.SaveChangesAsync();
        }

        private static async Task SeedClientesYUsuarios(AppDbContext context, IEncriptadorPassword encriptador)
        {
            if (!await context.Clientes.AnyAsync())
            {
                var clienteRegular = new Cliente("Lucía Pereira", "lucia.pereira@cliente.com", TipoCategoriaCliente.Regular);
                var clienteFrecuente = new Cliente("Mateo Silva", "mateo.silva@cliente.com", TipoCategoriaCliente.Premium);
                var clienteBloqueado = new Cliente("Sofía Castro", "sofia.castro@cliente.com", TipoCategoriaCliente.Regular);
                clienteBloqueado.Bloquear();

                await context.Clientes.AddRangeAsync(clienteRegular, clienteFrecuente, clienteBloqueado);
                await context.SaveChangesAsync();
            }

            if (await context.Usuarios.AnyAsync())
                return;

            var cliente = await context.Clientes.FirstAsync(c => c.Email == "mateo.silva@cliente.com");
            await context.Usuarios.AddRangeAsync(
                new Usuario("admin@montevideoalacarta.uy", encriptador.Hashear("Admin123!"), RolUsuario.Administrador),
                new Usuario("mateo.silva@cliente.com", encriptador.Hashear("Cliente123!"), RolUsuario.Cliente, cliente.Id));
            await context.SaveChangesAsync();
        }

        private static async Task SeedMenu(AppDbContext context)
        {
            if (await context.ProductosMenu.AnyAsync())
                return;

            var restaurantes = await context.Restaurantes.OrderBy(r => r.Id).ToListAsync();
            await context.ProductosMenu.AddRangeAsync(
                new ProductoMenu(restaurantes[0], "Chivito al plato", "Platos", "Lomo, huevo, jamón, queso y guarnición.", 690m),
                new ProductoMenu(restaurantes[0], "Milanesa napolitana", "Platos", "Milanesa con salsa, mozzarella y guarnición.", 620m),
                new ProductoMenu(restaurantes[0], "Flan casero", "Postres", "Flan con dulce de leche.", 190m),
                new ProductoMenu(restaurantes[1], "Bowl de quinoa", "Platos", "Quinoa, vegetales asados y hojas verdes.", 520m),
                new ProductoMenu(restaurantes[1], "Limonada de la casa", "Bebidas", "Limonada natural.", 160m),
                new ProductoMenu(restaurantes[2], "Pizza muzzarella", "Pizzas", "Muzzarella, salsa de tomate y orégano.", 450m),
                new ProductoMenu(restaurantes[2], "Ravioles de verdura", "Pastas", "Pasta fresca con salsa a elección.", 540m));
            await context.SaveChangesAsync();
        }

        private static async Task SeedReservas(AppDbContext context)
        {
            if (await context.Reservas.AnyAsync())
                return;

            var cliente = await context.Clientes.FirstAsync(c => c.Email == "mateo.silva@cliente.com");
            var restaurantes = await context.Restaurantes.OrderBy(r => r.Id).ToListAsync();
            var mesa = await context.Mesas.FirstAsync(m => m.RestauranteId == restaurantes[1].Id);
            var ahoraUtc = DateTime.UtcNow;
            var reserva = new Reserva(cliente, mesa, ahoraUtc.Date.AddDays(2), new TimeSpan(19, 0, 0), 2, ahoraUtc);
            reserva.AsignarMontoTotal(800m);
            await context.Reservas.AddAsync(reserva);
            await context.SaveChangesAsync();
        }

        private static async Task SeedPedidos(AppDbContext context)
        {
            if (await context.Pedidos.AnyAsync())
                return;

            var cliente = await context.Clientes.FirstAsync(c => c.Email == "mateo.silva@cliente.com");
            var restaurante = await context.Restaurantes.FirstAsync(r => r.Nombre == "La Esquina Criolla");
            var producto = await context.ProductosMenu.FirstAsync(p => p.RestauranteId == restaurante.Id && p.Nombre == "Chivito al plato");
            var pedido = new Pedido(cliente, restaurante, null, new[] { (producto, 1) }, DateTime.UtcNow);
            pedido.Confirmar();
            pedido.IniciarPreparacion();
            pedido.MarcarListo();
            pedido.Entregar();
            await context.Pedidos.AddAsync(pedido);
            await context.SaveChangesAsync();
        }
    }
}
