using MontevideoALaCarta.Domain.Repositories;

namespace MontevideoALaCarta.Application.Informes
{
    public class InformeOcupacionTabla : GeneradorInformeOcupacion
    {
        public InformeOcupacionTabla(IUnitOfWork unitOfWork) : base(unitOfWork) { }

        protected override string FormatearEncabezado(DateTime desde, DateTime hasta)
        {
            return $"=== INFORME DE OCUPACIÓN Y RECAUDACIÓN ({desde:dd/MM/yyyy} - {hasta:dd/MM/yyyy}) ===\n" +
                   $"{"ESPACIO",-25} | {"RESERVAS",8} | {"HORAS",6} | {"RECAUDADO",12}\n" +
                   new string('-', 60);
        }

        protected override string FormatearDetalleMesa(ResumenMesaDto detalle)
        {
            return $"{detalle.NombreMesa,-25} | {detalle.CantidadReservas,8} | {detalle.HorasReservadas,6} | ${detalle.TotalRecaudado,11:N2}";
        }

        protected override string FormatearPie(int totalHoras, decimal totalRecaudado)
        {
            return new string('-', 60) + "\n" +
                   $"TOTAL HORAS: {totalHoras} hs | RECAUDACIÓN TOTAL: ${totalRecaudado:N2}";
        }
    }
}