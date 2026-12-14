using MontevideoALaCarta.Application.Abstracciones;
using MontevideoALaCarta.Application.Dtos;
using MontevideoALaCarta.Domain.Entities;
using MontevideoALaCarta.Domain.Enums;
using MontevideoALaCarta.Domain.Excepciones;
using MontevideoALaCarta.Domain.Repositories;

namespace MontevideoALaCarta.Application.Services
{
    public class AuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEncriptadorPassword _encriptador;
        private readonly IGeneradorTokenJwt _generadorJwt;

        public AuthService(
            IUnitOfWork unitOfWork,
            IEncriptadorPassword encriptador,
            IGeneradorTokenJwt generadorJwt)
        {
            _unitOfWork = unitOfWork;
            _encriptador = encriptador;
            _generadorJwt = generadorJwt;
        }

        public async Task<AuthRespuestaDto> Registrar(RegistrarUsuarioDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Password) || dto.Password.Length < 6)
                throw new ExcepcionDeDominio("La contraseña debe tener al menos 6 caracteres.");

            if (await _unitOfWork.UsuarioRepository.ExisteEmail(dto.Email))
                throw new ExcepcionDeDominio($"El email '{dto.Email}' ya está registrado.");

            if (dto.Rol == RolUsuario.Cliente && dto.ClienteId.HasValue)
            {
                var cliente = await _unitOfWork.ClienteRepository.ObtenerPorId(dto.ClienteId.Value)
                    ?? throw new ExcepcionEntidadNoEncontrada("Cliente", dto.ClienteId.Value);
            }

            var hash = _encriptador.Hashear(dto.Password);
            var usuario = new Usuario(dto.Email, hash, dto.Rol, dto.ClienteId);

            await _unitOfWork.UsuarioRepository.Guardar(usuario);
            await _unitOfWork.Commit();

            return new AuthRespuestaDto
            {
                Token = _generadorJwt.GenerarToken(usuario),
                Email = usuario.Email,
                Rol = usuario.Rol,
                ClienteId = usuario.ClienteId
            };
        }

        public async Task<AuthRespuestaDto> Login(LoginDto dto)
        {
            var usuario = await _unitOfWork.UsuarioRepository.ObtenerPorEmail(dto.Email);
            if (usuario is null || !_encriptador.Verificar(dto.Password, usuario.PasswordHash))
                throw new ExcepcionDeDominio("Credenciales inválidas.");

            return new AuthRespuestaDto
            {
                Token = _generadorJwt.GenerarToken(usuario),
                Email = usuario.Email,
                Rol = usuario.Rol,
                ClienteId = usuario.ClienteId
            };
        }
    }
}