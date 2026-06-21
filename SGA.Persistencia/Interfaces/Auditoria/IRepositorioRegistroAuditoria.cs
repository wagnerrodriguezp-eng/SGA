using SGA.Dominio.Base;
using SGA.Dominio.Entidades.Auditoria;
using SGA.Dominio.Repositorio;
namespace SGA.Persistencia.Interfaces.Auditoria
{
    public interface IRepositorioRegistroAuditoria : IRepositorioBase<RegistroAuditoria>
    {
        Task<ResultadoOperacion> ObtenerAuditoriaPorEntidad(string entidad);
    }
}
