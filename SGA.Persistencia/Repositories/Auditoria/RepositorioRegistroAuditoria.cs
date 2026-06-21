using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SGA.Dominio.Base;
using SGA.Dominio.Entidades.Auditoria;
using SGA.Persistencia.Base;
using SGA.Persistencia.Context;
using SGA.Persistencia.Interfaces.Auditoria;

namespace SGA.Persistencia.Repositories.Auditoria
{
    public class RepositorioRegistroAuditoria : RepositorioBase<RegistroAuditoria>, IRepositorioRegistroAuditoria
    {
        private readonly SGAContexto _contexto;
        private readonly ILogger<RepositorioRegistroAuditoria> _logger;
        private readonly IConfiguration _configuracion;

        public RepositorioRegistroAuditoria(SGAContexto contexto,
                                    ILogger<RepositorioRegistroAuditoria> logger,
                                    IConfiguration configuracion) : base(contexto)
        {
            _contexto = contexto;
            _logger = logger;
            _configuracion = configuracion;
        }

        public async Task<ResultadoOperacion> ObtenerAuditoriaPorEntidad(string entidad)
        {
            ResultadoOperacion resultado = new ResultadoOperacion();
            try
            {
                resultado.Datos = await _contexto.RegistrosAuditoria
                                                 .Where(a => a.Entidad == entidad)
                                                 .OrderByDescending(a => a.FechaHora)
                                                 .ToListAsync();
            }
            catch (Exception ex)
            {
                resultado.Exito = false;
                resultado.Mensaje = _configuracion["ErrorRepositorioRegistroAuditoria:ObtenerPorEntidad"];
                _logger.LogError(resultado.Mensaje, ex.ToString());
            }
            return resultado;
        }
    }
}
