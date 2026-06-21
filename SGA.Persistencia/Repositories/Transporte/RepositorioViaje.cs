using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SGA.Dominio.Base;
using SGA.Dominio.Entidades.Transporte;
using SGA.Dominio.Enumeraciones;
using SGA.Modelo.Modelos;
using SGA.Persistencia.Base;
using SGA.Persistencia.Context;
using SGA.Persistencia.Interfaces.Transporte;

namespace SGA.Persistencia.Repositories.Transporte
{
    public class RepositorioViaje : RepositorioBase<Viaje>, IRepositorioViaje
    {
        private readonly SGAContexto _contexto;
        private readonly ILogger<RepositorioViaje> _logger;
        private readonly IConfiguration _configuracion;

        public RepositorioViaje(SGAContexto contexto,
                                    ILogger<RepositorioViaje> logger,
                                    IConfiguration configuracion) : base(contexto)
        {
            _contexto = contexto;
            _logger = logger;
            _configuracion = configuracion;
        }

        public async Task<ResultadoOperacion> ObtenerViajesPorEstado(EstadoViaje estado)
        {
            ResultadoOperacion resultado = new ResultadoOperacion();
            try
            {
                resultado.Datos = await _contexto.Viajes
                                                 .Where(v => v.Estado == estado && v.Eliminado == false)
                                                 .ToListAsync();
            }
            catch (Exception ex)
            {
                resultado.Exito = false;
                resultado.Mensaje = _configuracion["ErrorRepositorioViaje:ObtenerPorEstado"];
                _logger.LogError(resultado.Mensaje, ex.ToString());
            }
            return resultado;
        }

        public async Task<ResultadoOperacion> ObtenerDetalleViajes()
        {
            ResultadoOperacion resultado = new ResultadoOperacion();
            try
            {
                resultado.Datos = await (from viaje in _contexto.Viajes
                                         join ruta in _contexto.Rutas
                                              on viaje.RutaId equals ruta.Id
                                         join autobus in _contexto.Autobuses
                                              on viaje.AutobusId equals autobus.Id
                                         join conductor in _contexto.Conductores
                                              on viaje.ConductorId equals conductor.Id
                                         where viaje.Eliminado == false
                                         select new ModeloViajeDetalle
                                         {
                                             ViajeId = viaje.Id,
                                             Ruta = ruta.Nombre,
                                             Placa = autobus.Placa,
                                             Conductor = conductor.Nombres + " " + conductor.Apellidos,
                                             FechaProgramada = viaje.FechaProgramada,
                                             Estado = viaje.Estado.ToString(),
                                             CupoMaximo = viaje.CupoMaximo,
                                             CupoOcupado = viaje.CupoOcupado
                                         }).ToListAsync();
            }
            catch (Exception ex)
            {
                resultado.Exito = false;
                resultado.Mensaje = _configuracion["ErrorRepositorioViaje:ObtenerDetalle"];
                _logger.LogError(resultado.Mensaje, ex.ToString());
            }
            return resultado;
        }

        public override async Task<List<Viaje>> ObtenerTodosAsync()
        {
            return await _contexto.Viajes.Where(v => v.Eliminado == false).ToListAsync();
        }
    }
}
