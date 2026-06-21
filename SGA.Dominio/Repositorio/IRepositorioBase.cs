using SGA.Dominio.Base;
using System.Linq.Expressions;

namespace SGA.Dominio.Repositorio
{
    /// <summary>
    /// Contrato genérico que deben heredar todos los repositorios del sistema.
    /// </summary>
    /// <typeparam name="TEntidad">Entidad del dominio.</typeparam>
    public interface IRepositorioBase<TEntidad> where TEntidad : class
    {
        Task<TEntidad?> ObtenerPorIdAsync(int id);
        Task<List<TEntidad>> ObtenerTodosAsync();
        Task<ResultadoOperacion> ObtenerTodosAsync(Expression<Func<TEntidad, bool>> filtro);
        Task<ResultadoOperacion> GuardarAsync(TEntidad entidad);
        Task<ResultadoOperacion> ActualizarAsync(TEntidad entidad);
        Task<bool> ExisteAsync(Expression<Func<TEntidad, bool>> filtro);
    }
}
