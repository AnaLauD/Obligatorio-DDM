using MontevideoALaCarta.Domain.Enums;
using MontevideoALaCarta.Domain.Excepciones;

namespace MontevideoALaCarta.Domain.Entities
{
    public class Usuario
    {
        public int Id { get; private set; }
        public string Email { get; private set; } = null!;
        public string PasswordHash { get; private set; } = null!;
        public RolUsuario Rol { get; private set; }

        // Opcional: solo se completa si el usuario tiene rol Cliente
        public int? ClienteId { get; private set; }
        public Cliente? Cliente { get; private set; }

        private Usuario() { }

        public Usuario(string email, string passwordHash, RolUsuario rol, int? clienteId = null)
        {
            if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
                throw new ExcepcionDeDominio("El email del usuario no es válido.");
            if (string.IsNullOrWhiteSpace(passwordHash))
                throw new ExcepcionDeDominio("El hash de contraseña es obligatorio.");
            if (rol == RolUsuario.Cliente && (!clienteId.HasValue || clienteId.Value <= 0))
                throw new ExcepcionDeDominio("Un usuario con rol Cliente debe estar asociado a un cliente válido.");
            if (rol == RolUsuario.Administrador && clienteId.HasValue)
                throw new ExcepcionDeDominio("Un usuario Administrador no debe tener un ClienteId asociado.");

            Email = email.Trim().ToLowerInvariant();
            PasswordHash = passwordHash;
            Rol = rol;
            ClienteId = clienteId;
        }

        public void ActualizarPasswordHash(string nuevoPasswordHash)
        {
            if (string.IsNullOrWhiteSpace(nuevoPasswordHash))
                throw new ExcepcionDeDominio("El nuevo hash de contraseña no puede estar vacío.");

            PasswordHash = nuevoPasswordHash;
        }
    }
}