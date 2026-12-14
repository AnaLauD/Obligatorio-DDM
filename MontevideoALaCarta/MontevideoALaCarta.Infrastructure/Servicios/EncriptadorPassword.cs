using MontevideoALaCarta.Application.Abstracciones;
using MontevideoALaCarta.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace MontevideoALaCarta.Infrastructure.Servicios
{
    public class EncriptadorPassword : IEncriptadorPassword
    {
        private readonly PasswordHasher<Usuario> _hasher = new();

        public string Hashear(string passwordPlana)
        {
            return _hasher.HashPassword(null!, passwordPlana);
        }

        public bool Verificar(string passwordPlana, string passwordHash)
        {
            var resultado = _hasher.VerifyHashedPassword(null!, passwordHash, passwordPlana);
            return resultado != PasswordVerificationResult.Failed;
        }
    }
}