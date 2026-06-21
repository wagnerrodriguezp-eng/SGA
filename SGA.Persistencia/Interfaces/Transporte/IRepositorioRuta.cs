using SGA.Dominio.Base;
using SGA.Dominio.Entidades.Transporte;
using SGA.Dominio.Repositorio;
namespace SGA.Persistencia.Interfaces.Transporte
{
    public interface IRepositorioRuta : IRepositorioBase<Ruta>
    {
        Task<ResultadoOperacion> ObtenerRutasActivas();
    }
}
