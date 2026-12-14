using MontevideoALaCarta.Application.Abstracciones;

namespace MontevideoALaCarta.Infrastructure.Servicios
{
    public class RelojSistema : IRelojSistema
    {
        public DateTime UtcNow => DateTime.UtcNow;
    }
}