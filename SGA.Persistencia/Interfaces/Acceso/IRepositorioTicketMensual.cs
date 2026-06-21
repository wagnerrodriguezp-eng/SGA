using SGA.Dominio.Base;
using SGA.Dominio.Entidades.Acceso;
using SGA.Dominio.Repositorio;
namespace SGA.Persistencia.Interfaces.Acceso
{
    public interface IRepositorioTicketMensual : IRepositorioBase<TicketMensual>
    {
        Task<ResultadoOperacion> ObtenerTicketsVigentes(int usuarioId);
    }
}
