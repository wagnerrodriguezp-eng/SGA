using SGA.Dominio.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SGA.Dominio.Entidades.Auditoria
{
    [Table("RegistrosAuditoria", Schema = "Auditoria")]
    public sealed class RegistroAuditoria : EntidadBase<int>
    {
        [Column("RegistroAuditoriaId")]
        [Key]
        public override int Id { get; set; }

        public string? Entidad { get; set; }
        public string? Accion { get; set; }
        public int UsuarioId { get; set; }
        public DateTime FechaHora { get; set; }
        public string? Detalle { get; set; }
    }
}
