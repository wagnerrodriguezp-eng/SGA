using Microsoft.EntityFrameworkCore;
using SGA.Dominio.Entidades.Acceso;
using SGA.Dominio.Entidades.Auditoria;
using SGA.Dominio.Entidades.Operaciones;
using SGA.Dominio.Entidades.Seguridad;
using SGA.Dominio.Entidades.Transporte;

namespace SGA.Persistencia.Context
{
    /// <summary>
    /// Contexto de Entity Framework Core del Sistema de Gestión de Autobuses (SGA-ITLA).
    /// Centraliza el acceso a SQL Server para todos los schemas del sistema.
    /// </summary>
    public class SGAContexto : DbContext
    {
        public SGAContexto(DbContextOptions<SGAContexto> opciones) : base(opciones)
        {
        }

        // Seguridad
        public DbSet<Estudiante> Estudiantes { get; set; }
        public DbSet<Empleado> Empleados { get; set; }
        public DbSet<Conductor> Conductores { get; set; }
        public DbSet<Administrador> Administradores { get; set; }

        // Transporte
        public DbSet<Autobus> Autobuses { get; set; }
        public DbSet<Ruta> Rutas { get; set; }
        public DbSet<Parada> Paradas { get; set; }
        public DbSet<Horario> Horarios { get; set; }
        public DbSet<Viaje> Viajes { get; set; }

        // Acceso
        public DbSet<TicketMensual> TicketsMensuales { get; set; }
        public DbSet<TarjetaRecargable> TarjetasRecargables { get; set; }
        public DbSet<RegistroUso> RegistrosUso { get; set; }

        // Operaciones
        public DbSet<Incidencia> Incidencias { get; set; }

        // Auditoría
        public DbSet<RegistroAuditoria> RegistrosAuditoria { get; set; }
    }
}
