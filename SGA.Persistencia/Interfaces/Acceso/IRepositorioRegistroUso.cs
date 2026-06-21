using SGA.Dominio.Base;
using SGA.Dominio.Entidades.Acceso;
using SGA.Dominio.Repositorio;
namespace SGA.Persistencia.Interfaces.Acceso
{
    public interface IRepositorioRegistroUso : IRepositorioBase<RegistroUso>
    {
        Task<ResultadoOperacion> ObtenerUsosPorUsuario(int usuarioId);
    }
}
