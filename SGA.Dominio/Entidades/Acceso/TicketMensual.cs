using SGA.Dominio.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SGA.Dominio.Entidades.Acceso
{
    [Table("TicketsMensuales", Schema = "Acceso")]
    public sealed class TicketMensual : EntidadBase<int>, IAutorizacion
    {
        [Column("TicketMensualId")]
        [Key]
        public override int Id { get; set; }

        public int UsuarioId { get; set; }
        public DateTime FechaEmision { get; set; }
        public bool Activa { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaVencimiento { get; set; }

        public bool EsValida()
        {
            var hoy = DateTime.Now.Date;
            return Activa && hoy >= FechaInicio.Date && hoy <= FechaVencimiento.Date;
        }
    }
}
