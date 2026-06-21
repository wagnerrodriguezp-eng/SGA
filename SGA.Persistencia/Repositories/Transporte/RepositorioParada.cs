using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SGA.Dominio.Base;
using SGA.Dominio.Entidades.Transporte;
using SGA.Modelo.Modelos;
using SGA.Persistencia.Base;
using SGA.Persistencia.Context;
using SGA.Persistencia.Interfaces.Transporte;

namespace SGA.Persistencia.Repositories.Transporte
{
    public class RepositorioParada : RepositorioBase<Parada>, IRepositorioParada
    {
        private readonly SGAContexto _contexto;
        private readonly ILogger<RepositorioParada> _logger;
        private readonly IConfiguration _configuracion;

        public RepositorioParada(SGAContexto contexto,
                                    ILogger<RepositorioParada> logger,
                                    IConfiguration configuracion) : base(contexto)
        {
            _contexto = contexto;
            _logger = logger;
            _configuracion = configuracion;
        }

        public async Task<ResultadoOperacion> ObtenerParadasPorRuta(int rutaId)
        {
            ResultadoOperacion resultado = new ResultadoOperacion();
            try
            {
                resultado.Datos = await (from parada in _contexto.Paradas
                                         join ruta in _contexto.Rutas
                                              on parada.RutaId equals ruta.Id
                                         where parada.RutaId == rutaId && parada.Eliminado == false
                                         orderby parada.Orden
                                         select new ModeloParadaRuta
                                         {
                                             ParadaId = parada.Id,
                                             Parada = parada.Nombre,
                                             Orden = parada.Orden,
                                             Ruta = ruta.Nombre
                                         }).ToListAsync();
            }
            catch (Exception ex)
            {
                resultado.Exito = false;
                resultado.Mensaje = _configuracion["ErrorRepositorioParada:ObtenerPorRuta"];
                _logger.LogError(resultado.Mensaje, ex.ToString());
            }
            return resultado;
        }
    }
}
