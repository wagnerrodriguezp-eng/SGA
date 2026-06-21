using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SGA.Dominio.Base;
using SGA.Dominio.Entidades.Transporte;
using SGA.Dominio.Enumeraciones;
using SGA.Persistencia.Base;
using SGA.Persistencia.Context;
using SGA.Persistencia.Interfaces.Transporte;

namespace SGA.Persistencia.Repositories.Transporte
{
    public class RepositorioAutobus : RepositorioBase<Autobus>, IRepositorioAutobus
    {
        private readonly SGAContexto _contexto;
        private readonly ILogger<RepositorioAutobus> _logger;
        private readonly IConfiguration _configuracion;

        public RepositorioAutobus(SGAContexto contexto,
                                    ILogger<RepositorioAutobus> logger,
                                    IConfiguration configuracion) : base(contexto)
        {
            _contexto = contexto;
            _logger = logger;
            _configuracion = configuracion;
        }

        public async Task<ResultadoOperacion> ObtenerAutobusesDisponibles()
        {
            ResultadoOperacion resultado = new ResultadoOperacion();
            try
            {
                resultado.Datos = await _contexto.Autobuses
                                                 .Where(a => a.Estatus == EstatusAutobus.Disponible
                                                          && a.Eliminado == false)
                                                 .ToListAsync();
            }
            catch (Exception ex)
            {
                resultado.Exito = false;
                resultado.Mensaje = _configuracion["ErrorRepositorioAutobus:ObtenerDisponibles"];
                _logger.LogError(resultado.Mensaje, ex.ToString());
            }
            return resultado;
        }

        public override async Task<List<Autobus>> ObtenerTodosAsync()
        {
            return await _contexto.Autobuses.Where(a => a.Eliminado == false).ToListAsync();
        }
    }
}
