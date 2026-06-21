using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SGA.Dominio.Base;
using SGA.Dominio.Entidades.Seguridad;
using SGA.Persistencia.Base;
using SGA.Persistencia.Context;
using SGA.Persistencia.Interfaces.Seguridad;

namespace SGA.Persistencia.Repositories.Seguridad
{
    public class RepositorioEstudiante : RepositorioBase<Estudiante>, IRepositorioEstudiante
    {
        private readonly SGAContexto _contexto;
        private readonly ILogger<RepositorioEstudiante> _logger;
        private readonly IConfiguration _configuracion;

        public RepositorioEstudiante(SGAContexto contexto,
                                    ILogger<RepositorioEstudiante> logger,
                                    IConfiguration configuracion) : base(contexto)
        {
            _contexto = contexto;
            _logger = logger;
            _configuracion = configuracion;
        }

        public async Task<ResultadoOperacion> ObtenerEstudiantesActivos()
        {
            ResultadoOperacion resultado = new ResultadoOperacion();
            try
            {
                resultado.Datos = await _contexto.Estudiantes
                                                 .Where(e => e.Activo && e.Eliminado == false)
                                                 .ToListAsync();
            }
            catch (Exception ex)
            {
                resultado.Exito = false;
                resultado.Mensaje = _configuracion["ErrorRepositorioEstudiante:ObtenerActivos"];
                _logger.LogError(resultado.Mensaje, ex.ToString());
            }
            return resultado;
        }

        public override async Task<List<Estudiante>> ObtenerTodosAsync()
        {
            return await _contexto.Estudiantes.Where(e => e.Eliminado == false).ToListAsync();
        }
    }
}
