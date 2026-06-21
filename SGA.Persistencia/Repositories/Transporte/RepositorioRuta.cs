using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SGA.Dominio.Base;
using SGA.Dominio.Entidades.Transporte;
using SGA.Persistencia.Base;
using SGA.Persistencia.Context;
using SGA.Persistencia.Interfaces.Transporte;

namespace SGA.Persistencia.Repositories.Transporte
{
    public class RepositorioRuta : RepositorioBase<Ruta>, IRepositorioRuta
    {
        private readonly SGAContexto _contexto;
        private readonly ILogger<RepositorioRuta> _logger;
        private readonly IConfiguration _configuracion;

        public RepositorioRuta(SGAContexto contexto,
                                    ILogger<RepositorioRuta> logger,
                                    IConfiguration configuracion) : base(contexto)
        {
            _contexto = contexto;
            _logger = logger;
            _configuracion = configuracion;
        }

        public async Task<ResultadoOperacion> ObtenerRutasActivas()
        {
            ResultadoOperacion resultado = new ResultadoOperacion();
            try
            {
                resultado.Datos = await _contexto.Rutas
                                                 .Where(r => r.Activa && r.Eliminado == false)
                                                 .ToListAsync();
            }
            catch (Exception ex)
            {
                resultado.Exito = false;
                resultado.Mensaje = _configuracion["ErrorRepositorioRuta:ObtenerActivas"];
                _logger.LogError(resultado.Mensaje, ex.ToString());
            }
            return resultado;
        }

        public override async Task<List<Ruta>> ObtenerTodosAsync()
        {
            return await _contexto.Rutas.Where(r => r.Eliminado == false).ToListAsync();
        }
    }
}
