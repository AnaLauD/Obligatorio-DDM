using MontevideoALaCarta.Domain.Excepciones;

namespace MontevideoALaCarta.Domain.Entities
{
    public class Restaurante
    {
        public int Id { get; private set; }
        public string Nombre { get; private set; } = null!;
        public string TipoCocina { get; private set; } = null!;
        public string Barrio { get; private set; } = null!;
        public string Direccion { get; private set; } = null!;
        public bool Activo { get; private set; }

        private Restaurante() { }

        public Restaurante(string nombre, string tipoCocina, string barrio, string direccion)
        {
            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(tipoCocina) ||
                string.IsNullOrWhiteSpace(barrio) || string.IsNullOrWhiteSpace(direccion))
                throw new ExcepcionDeDominio("Nombre, tipo de cocina, barrio y dirección son obligatorios.");

            Nombre = nombre.Trim();
            TipoCocina = tipoCocina.Trim();
            Barrio = barrio.Trim();
            Direccion = direccion.Trim();
            Activo = true;
        }

        public void CambiarEstado(bool activo) => Activo = activo;
    }
}
