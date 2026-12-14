using MontevideoALaCarta.Domain.Entities;
using MontevideoALaCarta.Domain.Enums;
using MontevideoALaCarta.Infrastructure;
using MontevideoALaCarta.Infrastructure.BaseDeDatos;
using Microsoft.EntityFrameworkCore;

namespace MontevideoALaCarta.Tests.Infraestructura
{
    public class RepositoriosTests
    {
        private static AppDbContext CrearContextoEnMemoria()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public async Task MesaRepository_ObtenerConJerarquiaYReservas_CargaSubMesasYReservasDeLaFecha()
        {
            using var context = CrearContextoEnMemoria();
            using var uow = new UnitOfWork(context);

            var mesa11 = new Mesa("Mesa Comedor 11", 22, 4000m);
            var mesa7A = new Mesa("Mesa Comedor 7 A", 14, 2200m);
            var mesa7B = new Mesa("Mesa Comedor 7 B", 14, 2200m);
            mesa11.AgregarSubMesa(mesa7A);
            mesa11.AgregarSubMesa(mesa7B);

            var cliente = new Cliente("Nicolás De La Cruz", "nico@test.com");

            await uow.MesaRepository.Guardar(mesa11);
            await uow.ClienteRepository.Guardar(cliente);
            await uow.Commit();

            var ahoraUtc = new DateTime(2026, 12, 10, 12, 0, 0, DateTimeKind.Utc);
            var fechaReserva = new DateTime(2026, 12, 11);
            var reserva = new Reserva(cliente, mesa7A, fechaReserva, new TimeSpan(19, 0, 0), 1, ahoraUtc);
            reserva.AsignarMontoTotal(2200m);

            await uow.ReservaRepository.Guardar(reserva);
            await uow.Commit();

            // Limpiamos el change tracker para forzar lectura real desde la base en memoria
            context.ChangeTracker.Clear();

            var recuperado = await uow.MesaRepository.ObtenerConJerarquiaYReservas(mesa11.Id, fechaReserva);

            Assert.NotNull(recuperado);
            Assert.Equal(2, recuperado!.SubMesas.Count);
            var subA = recuperado.SubMesas.First(s => s.Nombre == "Mesa Comedor 7 A");
            Assert.Single(subA.Reservas);
        }

        [Fact]
        public async Task ReservaRepository_ObtenerPorClientePaginado_RespetaPaginacionYTotal()
        {
            using var context = CrearContextoEnMemoria();
            using var uow = new UnitOfWork(context);

            var cliente = new Cliente("Rodrigo Bentancur", "rodrigo@test.com", TipoCategoriaCliente.Premium);
            var mesa = new Mesa("Mesa del patio 1", 4, 1200m);
            await uow.ClienteRepository.Guardar(cliente);
            await uow.MesaRepository.Guardar(mesa);
            await uow.Commit();

            var ahoraUtc = new DateTime(2026, 12, 10, 12, 0, 0, DateTimeKind.Utc);
            for (int i = 0; i < 5; i++)
            {
                var r = new Reserva(cliente, mesa, new DateTime(2026, 12, 11 + i), new TimeSpan(18, 0, 0), 1, ahoraUtc);
                r.AsignarMontoTotal(1200m);
                await uow.ReservaRepository.Guardar(r);
            }
            await uow.Commit();

            var (items, total) = await uow.ReservaRepository.ObtenerPorClientePaginado(cliente.Id, pagina: 2, tamanioPagina: 2);

            Assert.Equal(5, total);
            Assert.Equal(2, items.Count);
        }

        [Fact]
        public async Task PedidoRepository_RecuperaDetallesYTotalConRelaciones()
        {
            using var context = CrearContextoEnMemoria();
            using var uow = new UnitOfWork(context);

            var cliente = new Cliente("Ana Pérez", "ana@example.com");
            var restaurante = new Restaurante("La Esquina Criolla", "Uruguaya", "Centro", "18 de Julio 1000");
            await uow.ClienteRepository.Guardar(cliente);
            await uow.RestauranteRepository.Guardar(restaurante);
            await uow.Commit();

            var producto = new ProductoMenu(restaurante, "Chivito", "Platos", null, 650m);
            await uow.ProductoMenuRepository.Guardar(producto);
            await uow.Commit();

            var pedido = new Pedido(cliente, restaurante, null, new[] { (producto, 2) }, DateTime.UtcNow);
            await uow.PedidoRepository.Guardar(pedido);
            await uow.Commit();
            context.ChangeTracker.Clear();

            var recuperado = await uow.PedidoRepository.ObtenerPorId(pedido.Id);

            Assert.NotNull(recuperado);
            Assert.Equal("Ana Pérez", recuperado!.Cliente.Nombre);
            Assert.Equal("La Esquina Criolla", recuperado.Restaurante.Nombre);
            Assert.Equal(1300m, recuperado.Total);
            Assert.Equal("Chivito", Assert.Single(recuperado.Detalles).NombreProducto);
        }
    }
}