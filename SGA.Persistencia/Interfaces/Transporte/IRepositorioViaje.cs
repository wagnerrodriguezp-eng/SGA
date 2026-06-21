using SGA.Dominio.Base;
using SGA.Dominio.Entidades.Transporte;
using SGA.Dominio.Repositorio;
using SGA.Dominio.Enumeraciones;
namespace SGA.Persistencia.Interfaces.Transporte
{
    public interface IRepositorioViaje : IRepositorioBase<Viaje>
    {
        Task<ResultadoOperacion> ObtenerViajesPorEstado(EstadoViaje estado);
        Task<ResultadoOperacion> ObtenerDetalleViajes();
    }
}
