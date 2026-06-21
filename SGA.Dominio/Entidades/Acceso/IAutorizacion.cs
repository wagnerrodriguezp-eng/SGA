namespace SGA.Dominio.Entidades.Acceso
{
    /// <summary>
    /// Contrato común de las autorizaciones de uso del transporte. Permite que el
    /// ServicioAcceso trate a TicketMensual y TarjetaRecargable de forma uniforme
    /// (Principio de Sustitución de Liskov y Abierto/Cerrado).
    /// </summary>
    public interface IAutorizacion
    {
        int UsuarioId { get; set; }
        DateTime FechaEmision { get; set; }
        bool Activa { get; set; }

        /// <summary>Cada variante define su propia regla de validez.</summary>
        bool EsValida();
    }
}
