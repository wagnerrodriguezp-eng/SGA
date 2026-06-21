using SGA.Dominio.Base;
using SGA.Dominio.Entidades.Acceso;
using SGA.Dominio.Repositorio;
namespace SGA.Persistencia.Interfaces.Acceso
{
    public interface IRepositorioTarjetaRecargable : IRepositorioBase<TarjetaRecargable>
    {
        Task<ResultadoOperacion> ObtenerTarjetaPorNumero(string numeroTarjeta);
    }
}
