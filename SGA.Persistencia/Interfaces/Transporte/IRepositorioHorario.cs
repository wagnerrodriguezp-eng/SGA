using SGA.Dominio.Base;
using SGA.Dominio.Entidades.Transporte;
using SGA.Dominio.Repositorio;
namespace SGA.Persistencia.Interfaces.Transporte
{
    public interface IRepositorioHorario : IRepositorioBase<Horario>
    {
        Task<ResultadoOperacion> ObtenerHorariosPorRuta(int rutaId);
    }
}
