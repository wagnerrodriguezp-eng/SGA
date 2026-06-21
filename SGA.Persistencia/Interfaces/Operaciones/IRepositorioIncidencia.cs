using SGA.Dominio.Base;
using SGA.Dominio.Entidades.Operaciones;
using SGA.Dominio.Repositorio;
namespace SGA.Persistencia.Interfaces.Operaciones
{
    public interface IRepositorioIncidencia : IRepositorioBase<Incidencia>
    {
        Task<ResultadoOperacion> ObtenerIncidenciasPorViaje(int viajeId);
    }
}
