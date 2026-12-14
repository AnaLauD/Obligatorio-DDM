namespace MontevideoALaCarta.Application.DTOs
{
    public class CrearMesaDto
    {
        public string Nombre { get; set; } = null!;
        public int Capacidad { get; set; }
        public decimal ConsumoMinimoPorHora { get; set; }
        public int? MesaPadreId { get; set; }
        public int RestauranteId { get; set; }
    }

    public class MesaDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public int Capacidad { get; set; }
        public bool Inactiva { get; set; }
        public decimal ConsumoMinimoPorHora { get; set; }
        public int? MesaPadreId { get; set; }
        public int? RestauranteId { get; set; }
        public bool EsCompuesta { get; set; }
        public List<int> SubMesasIds { get; set; } = new();
    }

    public record FranjaHorariaDto(
        TimeSpan HoraInicio,
        TimeSpan HoraFin,
        bool Disponible,
        string? MotivoNoDisponible
    );

    public record DisponibilidadMesaDto(
        int MesaId,
        string MesaNombre,
        DateTime Fecha,
        bool Inactiva,
        IReadOnlyList<FranjaHorariaDto> Franjas
    );
}