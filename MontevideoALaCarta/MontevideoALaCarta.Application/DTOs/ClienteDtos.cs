using MontevideoALaCarta.Domain.Enums;

namespace MontevideoALaCarta.Application.Dtos
{
    public class CrearClienteDto
    {
        public string Nombre { get; set; } = null!;
        public string Email { get; set; } = null!;
        public TipoCategoriaCliente TipoCategoria { get; set; } = TipoCategoriaCliente.Regular;
    }

    public class ClienteDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string Email { get; set; } = null!;
        public bool Bloqueado { get; set; }
        public TipoCategoriaCliente TipoCategoria { get; set; }
    }
}