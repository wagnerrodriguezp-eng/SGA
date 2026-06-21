using SGA.Dominio.Base;
using SGA.Dominio.Entidades.Transporte;
using SGA.Dominio.Repositorio;
using SGA.Dominio.Enumeraciones;
namespace SGA.Persistencia.Interfaces.Transporte
{
    public interface IRepositorioAutobus : IRepositorioBase<Autobus>
    {
        Task<ResultadoOperacion> ObtenerAutobusesDisponibles();
    }
}
