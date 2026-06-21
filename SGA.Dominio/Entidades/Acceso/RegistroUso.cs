using SGA.Dominio.Base;
using SGA.Dominio.Enumeraciones;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SGA.Dominio.Entidades.Acceso
{
    [Table("RegistrosUso", Schema = "Acceso")]
    public sealed class RegistroUso : EntidadBase<int>
    {
        [Column("RegistroUsoId")]
        [Key]
        public override int Id { get; set; }

        public int UsuarioId { get; set; }
        public int ViajeId { get; set; }
        public int AutorizacionId { get; set; }
        public DateTime FechaHora { get; set; }
        public ResultadoAcceso Resultado { get; set; }
    }
}
