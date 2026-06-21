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
    public class RepositorioHorario : RepositorioBase<Horario>, IRepositorioHorario
    {
        private readonly SGAContexto _contexto;
        private readonly ILogger<RepositorioHorario> _logger;
        private readonly IConfiguration _configuracion;

        public RepositorioHorario(SGAContexto contexto,
                                    ILogger<RepositorioHorario> logger,
                                    IConfiguration configuracion) : base(contexto)
        {
            _contexto = contexto;
            _logger = logger;
            _configuracion = configuracion;
        }

        public async Task<ResultadoOperacion> ObtenerHorariosPorRuta(int rutaId)
        {
            ResultadoOperacion resultado = new ResultadoOperacion();
            try
            {
                resultado.Datos = await _contexto.Horarios
                                                 .Where(h => h.RutaId == rutaId && h.Eliminado == false)
                                                 .OrderBy(h => h.HoraSalida)
                                                 .ToListAsync();
            }
            catch (Exception ex)
            {
                resultado.Exito = false;
                resultado.Mensaje = _configuracion["ErrorRepositorioHorario:ObtenerPorRuta"];
                _logger.LogError(resultado.Mensaje, ex.ToString());
            }
            return resultado;
        }
    }
}
