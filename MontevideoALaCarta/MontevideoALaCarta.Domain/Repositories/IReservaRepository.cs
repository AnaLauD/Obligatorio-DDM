using MontevideoALaCarta.Domain.Entities;

namespace MontevideoALaCarta.Domain.Repositories
{
    public interface IReservaRepository
    {
        Task<Reserva?> ObtenerPorId(int id);
        Task<(List<Reserva> Items, int TotalRegistros)> ObtenerPorClientePaginado(int clienteId, int pagina, int tamanioPagina);
        Task<List<Reserva>> ObtenerPorMesaYFecha(int mesaId, DateTime fecha);
        Task<List<Reserva>> ObtenerPorRangoFechas(DateTime desde, DateTime hasta);
        Task Guardar(Reserva reserva);
    }
}