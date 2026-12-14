using System.Text;
using MontevideoALaCarta.Application.Informes;
using MontevideoALaCarta.Domain.Enums;
using MontevideoALaCarta.Domain.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MontevideoALaCarta.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = nameof(RolUsuario.Administrador))]
    public class InformesController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public InformesController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet("ocupacion")]
        public async Task<IActionResult> ObtenerInformeOcupacion(
            [FromQuery] DateTime desde,
            [FromQuery] DateTime hasta,
            [FromQuery] string formato = "tabla")
        {
            GeneradorInformeOcupacion generador = formato.Trim().ToLowerInvariant() switch
            {
                "csv" => new InformeOcupacionCsv(_unitOfWork),
                _ => new InformeOcupacionTabla(_unitOfWork)
            };

            var contenido = await generador.GenerarInforme(desde, hasta);
            return Ok(new { formato = formato.ToLowerInvariant(), reporte = contenido });
        }

        [HttpGet("ventas")]
        public async Task<IActionResult> ObtenerInformeVentas(
            [FromQuery] DateTime desde,
            [FromQuery] DateTime hasta,
            [FromQuery] string formato = "tabla")
        {
            if (desde.Date > hasta.Date)
                return BadRequest("La fecha inicial no puede ser posterior a la fecha final.");

            var pedidos = await _unitOfWork.PedidoRepository.ListarPorRangoFechas(
                desde.Date,
                hasta.Date.AddDays(1));
            var ventas = pedidos
                .Where(p => p.Estado == EstadoPedido.Entregado)
                .GroupBy(p => p.Restaurante.Nombre)
                .Select(grupo => new
                {
                    Restaurante = grupo.Key,
                    CantidadPedidos = grupo.Count(),
                    TotalVendido = grupo.Sum(p => p.Total)
                })
                .OrderBy(fila => fila.Restaurante)
                .ToList();

            if (formato.Equals("csv", StringComparison.OrdinalIgnoreCase))
            {
                var csv = new StringBuilder("Restaurante,CantidadPedidos,TotalVendido\r\n");
                foreach (var venta in ventas)
                    csv.Append('"').Append(venta.Restaurante.Replace("\"", "\"\"")).Append("\",")
                        .Append(venta.CantidadPedidos).Append(',')
                        .Append(venta.TotalVendido.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture))
                        .Append("\r\n");

                return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", "ventas.csv");
            }

            if (!formato.Equals("tabla", StringComparison.OrdinalIgnoreCase))
                return BadRequest("El formato debe ser 'tabla' o 'csv'.");

            return Ok(new { desde = desde.Date, hasta = hasta.Date, ventas });
        }
    }
}