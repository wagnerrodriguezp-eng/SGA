using Microsoft.EntityFrameworkCore;
using SGA.Dominio.Base;
using SGA.Dominio.Repositorio;
using SGA.Persistencia.Context;
using System.Linq.Expressions;

namespace SGA.Persistencia.Base
{
    /// <summary>
    /// Implementación genérica de las operaciones de persistencia comunes
    /// sobre Entity Framework Core. Todos los repositorios la heredan.
    /// </summary>
    public abstract class RepositorioBase<TEntidad> : IRepositorioBase<TEntidad> where TEntidad : class
    {
        private readonly SGAContexto _contexto;
        private DbSet<TEntidad> Entidad { get; set; }

        public RepositorioBase(SGAContexto contexto)
        {
            _contexto = contexto;
            Entidad = _contexto.Set<TEntidad>();
        }

        public virtual async Task<ResultadoOperacion> GuardarAsync(TEntidad entidad)
        {
            ResultadoOperacion resultado = new ResultadoOperacion();
            try
            {
                await Entidad.AddAsync(entidad);
                await _contexto.SaveChangesAsync();
            }
            catch (Exception)
            {
                resultado.Exito = false;
                resultado.Mensaje = "Ocurrió un error guardando los datos.";
            }
            return resultado;
        }

        public virtual async Task<ResultadoOperacion> ActualizarAsync(TEntidad entidad)
        {
            ResultadoOperacion resultado = new ResultadoOperacion();
            try
            {
                Entidad.Update(entidad);
                await _contexto.SaveChangesAsync();
            }
            catch (Exception)
            {
                resultado.Exito = false;
                resultado.Mensaje = "Ocurrió un error actualizando los datos.";
            }
            return resultado;
        }

        public virtual async Task<ResultadoOperacion> ObtenerTodosAsync(Expression<Func<TEntidad, bool>> filtro)
        {
            ResultadoOperacion resultado = new ResultadoOperacion();
            try
            {
                resultado.Datos = await Entidad.Where(filtro).ToListAsync();
            }
            catch (Exception)
            {
                resultado.Exito = false;
                resultado.Mensaje = "Ocurrió un error obteniendo los datos.";
            }
            return resultado;
        }

        public virtual async Task<TEntidad?> ObtenerPorIdAsync(int id)
        {
            return await Entidad.FindAsync(id);
        }

        public virtual async Task<List<TEntidad>> ObtenerTodosAsync()
        {
            return await Entidad.ToListAsync();
        }

        public virtual async Task<bool> ExisteAsync(Expression<Func<TEntidad, bool>> filtro)
        {
            return await Entidad.AnyAsync(filtro);
        }
    }
}
