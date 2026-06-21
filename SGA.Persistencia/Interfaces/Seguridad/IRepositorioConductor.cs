using SGA.Dominio.Base;
using SGA.Dominio.Entidades.Seguridad;
using SGA.Dominio.Repositorio;
using SGA.Dominio.Enumeraciones;
namespace SGA.Persistencia.Interfaces.Seguridad
{
    public interface IRepositorioConductor : IRepositorioBase<Conductor>
    {
        Task<ResultadoOperacion> ObtenerConductoresActivos();
    }
}
