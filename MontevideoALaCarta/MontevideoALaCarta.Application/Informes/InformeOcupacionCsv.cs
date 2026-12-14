using MontevideoALaCarta.Domain.Repositories;

namespace MontevideoALaCarta.Application.Informes
{
    public class InformeOcupacionCsv : GeneradorInformeOcupacion
    {
        public InformeOcupacionCsv(IUnitOfWork unitOfWork) : base(unitOfWork) { }

        protected override string FormatearEncabezado(DateTime desde, DateTime hasta)
        {
            return $"Periodo,{desde:yyyy-MM-dd},{hasta:yyyy-MM-dd}\nMesaId,Mesa,CantidadReservas,HorasReservadas,TotalRecaudado";
        }

        protected override string FormatearDetalleMesa(ResumenMesaDto detalle)
        {
            return $"{detalle.MesaId},\"{detalle.NombreMesa}\",{detalle.CantidadReservas},{detalle.HorasReservadas},{detalle.TotalRecaudado:F2}";
        }

        protected override string FormatearPie(int totalHoras, decimal totalRecaudado)
        {
            return $"TOTAL,,,{totalHoras},{totalRecaudado:F2}";
        }
    }
}