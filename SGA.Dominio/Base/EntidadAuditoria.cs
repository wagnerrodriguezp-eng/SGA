namespace SGA.Dominio.Base
{
    /// <summary>
    /// Campos de auditoría comunes a todas las entidades del dominio.
    /// </summary>
    public abstract class EntidadAuditoria
    {
        protected EntidadAuditoria()
        {
            this.FechaCreacion = DateTime.Now;
            this.Eliminado = false;
        }

        public DateTime FechaCreacion { get; set; }
        public int UsuarioCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
        public int? UsuarioModificacion { get; set; }
        public DateTime? FechaEliminacion { get; set; }
        public int? UsuarioEliminacion { get; set; }
        public bool? Eliminado { get; set; }
    }
}
