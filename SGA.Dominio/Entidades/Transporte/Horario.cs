using SGA.Dominio.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SGA.Dominio.Entidades.Transporte
{
    [Table("Horarios", Schema = "Transporte")]
    public sealed class Horario : EntidadBase<int>
    {
        [Column("HorarioId")]
        [Key]
        public override int Id { get; set; }

        public int RutaId { get; set; }
        public TimeSpan HoraSalida { get; set; }
        public TimeSpan HoraLlegada { get; set; }
        public string? DiasOperacion { get; set; }
    }
}
