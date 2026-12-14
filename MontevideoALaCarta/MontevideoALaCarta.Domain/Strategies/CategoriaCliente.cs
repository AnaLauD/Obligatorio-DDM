using MontevideoALaCarta.Domain.Enums;
using MontevideoALaCarta.Domain.Excepciones;

namespace MontevideoALaCarta.Domain.Strategies
{
    public interface CategoriaCliente
    {
        decimal CalcularDescuento(decimal montoBase);
    }

    public class ClienteGeneral : CategoriaCliente
    {
        public decimal CalcularDescuento(decimal montoBase) => 0m;
    }

    public class ClienteFrecuente : CategoriaCliente
    {
        private const decimal PorcentajeDescuento = 0.15m; 
        public decimal CalcularDescuento(decimal montoBase) => montoBase * PorcentajeDescuento;
    }

    public static class FabricaCategoriaCliente
    {
        public static CategoriaCliente Crear(TipoCategoriaCliente tipo) => tipo switch
        {
            TipoCategoriaCliente.Regular => new ClienteGeneral(),
            TipoCategoriaCliente.Premium => new ClienteFrecuente(),
            _ => throw new ExcepcionDeDominio($"Categoría de cliente no soportada: {tipo}.")
        };
    }
}