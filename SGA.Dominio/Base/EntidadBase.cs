namespace SGA.Dominio.Base
{
    /// <summary>
    /// Entidad base con identificador genérico. Hereda los campos de auditoría.
    /// </summary>
    /// <typeparam name="TTipo">Tipo de dato del identificador (PK).</typeparam>
    public abstract class EntidadBase<TTipo> : EntidadAuditoria
    {
        public abstract TTipo Id { get; set; }
    }
}
