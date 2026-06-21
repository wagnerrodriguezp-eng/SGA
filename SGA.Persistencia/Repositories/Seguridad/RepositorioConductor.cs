using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SGA.Dominio.Base;
using SGA.Dominio.Entidades.Seguridad;
using SGA.Dominio.Enumeraciones;
using SGA.Persistencia.Base;
using SGA.Persistencia.Context;
using SGA.Persistencia.Interfaces.Seguridad;

namespace SGA.Persistencia.Repositories.Seguridad
{
    public class RepositorioConductor : RepositorioBase<Conductor>, IRepositorioConductor
    {
        private readonly SGAContexto _contexto;
        private readonly ILogger<RepositorioConductor> _logger;
        private readonly IConfiguration _configuracion;

        public RepositorioConductor(SGAContexto contexto,
                                    ILogger<RepositorioConductor> logger,
                                    IConfiguration configuracion) : base(contexto)
        {
            _contexto = contexto;
            _logger = logger;
            _configuracion = configuracion;
        }

        public async Task<ResultadoOperacion> ObtenerConductoresActivos()
        {
            ResultadoOperacion resultado = new ResultadoOperacion();
            try
            {
                resultado.Datos = await _contexto.Conductores
                                                 .Where(c => c.Estatus == EstatusConductor.Activo
                                                          && c.Eliminado == false)
                                                 .ToListAsync();
            }
            catch (Exception ex)
            {
                resultado.Exito = false;
                resultado.Mensaje = _configuracion["ErrorRepositorioConductor:ObtenerActivos"];
                _logger.LogError(resultado.Mensaje, ex.ToString());
            }
            return resultado;
        }

        public override async Task<List<Conductor>> ObtenerTodosAsync()
        {
            return await _contexto.Conductores.Where(c => c.Eliminado == false).ToListAsync();
        }
    }
}
