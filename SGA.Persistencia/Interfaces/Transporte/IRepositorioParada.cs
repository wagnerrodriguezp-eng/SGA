using SGA.Dominio.Base;
using SGA.Dominio.Entidades.Transporte;
using SGA.Dominio.Repositorio;
namespace SGA.Persistencia.Interfaces.Transporte
{
    public interface IRepositorioParada : IRepositorioBase<Parada>
    {
        Task<ResultadoOperacion> ObtenerParadasPorRuta(int rutaId);
    }
}
