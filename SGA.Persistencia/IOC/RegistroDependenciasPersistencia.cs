using Microsoft.Extensions.DependencyInjection;
using SGA.Persistencia.Interfaces.Acceso;
using SGA.Persistencia.Interfaces.Auditoria;
using SGA.Persistencia.Interfaces.Operaciones;
using SGA.Persistencia.Interfaces.Seguridad;
using SGA.Persistencia.Interfaces.Transporte;
using SGA.Persistencia.Repositories.Acceso;
using SGA.Persistencia.Repositories.Auditoria;
using SGA.Persistencia.Repositories.Operaciones;
using SGA.Persistencia.Repositories.Seguridad;
using SGA.Persistencia.Repositories.Transporte;

namespace SGA.Persistencia.IOC
{
    /// <summary>
    /// Registro de todos los repositorios de la capa de persistencia en el contenedor
    /// de inyección de dependencias. Se invoca desde la capa de presentación (SGA.API).
    /// </summary>
    public static class RegistroDependenciasPersistencia
    {
        public static IServiceCollection AgregarPersistencia(this IServiceCollection servicios)
        {
            // Seguridad
            servicios.AddScoped<IRepositorioEstudiante, RepositorioEstudiante>();
            servicios.AddScoped<IRepositorioEmpleado, RepositorioEmpleado>();
            servicios.AddScoped<IRepositorioConductor, RepositorioConductor>();
            servicios.AddScoped<IRepositorioAdministrador, RepositorioAdministrador>();

            // Transporte
            servicios.AddScoped<IRepositorioAutobus, RepositorioAutobus>();
            servicios.AddScoped<IRepositorioRuta, RepositorioRuta>();
            servicios.AddScoped<IRepositorioParada, RepositorioParada>();
            servicios.AddScoped<IRepositorioHorario, RepositorioHorario>();
            servicios.AddScoped<IRepositorioViaje, RepositorioViaje>();

            // Acceso
            servicios.AddScoped<IRepositorioTicketMensual, RepositorioTicketMensual>();
            servicios.AddScoped<IRepositorioTarjetaRecargable, RepositorioTarjetaRecargable>();
            servicios.AddScoped<IRepositorioRegistroUso, RepositorioRegistroUso>();

            // Operaciones
            servicios.AddScoped<IRepositorioIncidencia, RepositorioIncidencia>();

            // Auditoría
            servicios.AddScoped<IRepositorioRegistroAuditoria, RepositorioRegistroAuditoria>();

            return servicios;
        }
    }
}
