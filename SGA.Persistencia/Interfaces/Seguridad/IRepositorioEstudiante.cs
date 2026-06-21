using SGA.Dominio.Base;
using SGA.Dominio.Entidades.Seguridad;
using SGA.Dominio.Repositorio;
namespace SGA.Persistencia.Interfaces.Seguridad
{
    public interface IRepositorioEstudiante : IRepositorioBase<Estudiante>
    {
        Task<ResultadoOperacion> ObtenerEstudiantesActivos();
    }
}
