using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SGA.Dominio.Base;
using SGA.Dominio.Entidades.Operaciones;
using SGA.Persistencia.Base;
using SGA.Persistencia.Context;
using SGA.Persistencia.Interfaces.Operaciones;

namespace SGA.Persistencia.Repositories.Operaciones
{
    public class RepositorioIncidencia : RepositorioBase<Incidencia>, IRepositorioIncidencia
    {
        private readonly SGAContexto _contexto;
        private readonly ILogger<RepositorioIncidencia> _logger;
        private readonly IConfiguration _configuracion;

        public RepositorioIncidencia(SGAContexto contexto,
                                    ILogger<RepositorioIncidencia> logger,
                                    IConfiguration configuracion) : base(contexto)
        {
            _contexto = contexto;
            _logger = logger;
            _configuracion = configuracion;
        }

        public async Task<ResultadoOperacion> ObtenerIncidenciasPorViaje(int viajeId)
        {
            ResultadoOperacion resultado = new ResultadoOperacion();
            try
            {
                resultado.Datos = await _contexto.Incidencias
                                                 .Where(i => i.ViajeId == viajeId && i.Eliminado == false)
                                                 .OrderByDescending(i => i.FechaHora)
                                                 .ToListAsync();
            }
            catch (Exception ex)
            {
                resultado.Exito = false;
                resultado.Mensaje = _configuracion["ErrorRepositorioIncidencia:ObtenerPorViaje"];
                _logger.LogError(resultado.Mensaje, ex.ToString());
            }
            return resultado;
        }
    }
}
