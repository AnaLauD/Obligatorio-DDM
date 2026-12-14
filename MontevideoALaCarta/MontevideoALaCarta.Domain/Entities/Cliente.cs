using MontevideoALaCarta.Domain.Enums;
using MontevideoALaCarta.Domain.Excepciones;
using MontevideoALaCarta.Domain.Strategies;

namespace MontevideoALaCarta.Domain.Entities
{
    public class Cliente
    {
        public int Id { get; private set; }
        public string Nombre { get; private set; } = null!;
        public string Email { get; private set; } = null!;
        public bool Bloqueado { get; private set; }
        public TipoCategoriaCliente TipoCategoria { get; private set; }
        public CategoriaCliente Categoria { get; private set; } = null!;

        private Cliente() { }

        public Cliente(string nombre, string email, TipoCategoriaCliente tipoCategoria = TipoCategoriaCliente.Regular)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ExcepcionDeDominio("El nombre del cliente es obligatorio.");
            if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
                throw new ExcepcionDeDominio("El email del cliente no es válido.");

            Nombre = nombre.Trim();
            Email = email.Trim().ToLowerInvariant();
            Bloqueado = false;
            CambiarCategoria(tipoCategoria);
        }

        public void Bloquear() => Bloqueado = true;

        public void Desbloquear() => Bloqueado = false;

        public bool PuedeReservar() => !Bloqueado;

        public void CambiarCategoria(TipoCategoriaCliente nuevaCategoria)
        {
            Categoria = FabricaCategoriaCliente.Crear(nuevaCategoria);
            TipoCategoria = nuevaCategoria;
        }

        public decimal CalcularDescuentoCategoria(decimal montoBase)
        {
            Categoria ??= FabricaCategoriaCliente.Crear(TipoCategoria);
            return Categoria.CalcularDescuento(montoBase);
        }
    }
}