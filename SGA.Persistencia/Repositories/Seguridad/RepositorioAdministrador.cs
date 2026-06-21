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
    public class RepositorioAdministrador : RepositorioBase<Administrador>, IRepositorioAdministrador
    {
        private readonly SGAContexto _contexto;
        private readonly ILogger<RepositorioAdministrador> _logger;
        private readonly IConfiguration _configuracion;

        public RepositorioAdministrador(SGAContexto contexto,
                                    ILogger<RepositorioAdministrador> logger,
                                    IConfiguration configuracion) : base(contexto)
        {
            _contexto = contexto;
            _logger = logger;
            _configuracion = configuracion;
        }

        public override async Task<List<Administrador>> ObtenerTodosAsync()
        {
            return await _contexto.Administradores.Where(a => a.Eliminado == false).ToListAsync();
        }
    }
}
