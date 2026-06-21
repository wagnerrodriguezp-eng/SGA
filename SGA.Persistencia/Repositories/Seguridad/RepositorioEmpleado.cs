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
    public class RepositorioEmpleado : RepositorioBase<Empleado>, IRepositorioEmpleado
    {
        private readonly SGAContexto _contexto;
        private readonly ILogger<RepositorioEmpleado> _logger;
        private readonly IConfiguration _configuracion;

        public RepositorioEmpleado(SGAContexto contexto,
                                    ILogger<RepositorioEmpleado> logger,
                                    IConfiguration configuracion) : base(contexto)
        {
            _contexto = contexto;
            _logger = logger;
            _configuracion = configuracion;
        }

        public override async Task<List<Empleado>> ObtenerTodosAsync()
        {
            return await _contexto.Empleados.Where(e => e.Eliminado == false).ToListAsync();
        }
    }
}
