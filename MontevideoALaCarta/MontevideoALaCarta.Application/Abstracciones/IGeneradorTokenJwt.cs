using MontevideoALaCarta.Domain.Entities;

namespace MontevideoALaCarta.Application.Abstracciones
{
    public interface IGeneradorTokenJwt
    {
        string GenerarToken(Usuario usuario);
    }
}