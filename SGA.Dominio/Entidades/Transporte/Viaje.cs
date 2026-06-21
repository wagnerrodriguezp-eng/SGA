using SGA.Dominio.Base;
using SGA.Dominio.Enumeraciones;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SGA.Dominio.Entidades.Transporte
{
    [Table("Viajes", Schema = "Transporte")]
    public sealed class Viaje : EntidadBase<int>
    {
        [Column("ViajeId")]
        [Key]
        public override int Id { get; set; }

        public int RutaId { get; set; }
        public int AutobusId { get; set; }
        public int ConductorId { get; set; }
        public int HorarioId { get; set; }
        public DateTime FechaProgramada { get; set; }
        public EstadoViaje Estado { get; set; }
        public int CupoMaximo { get; set; }
        public int CupoOcupado { get; set; }

        /// <summary>Regla de dominio: indica si el viaje aún tiene cupo disponible.</summary>
        [NotMapped]
        public bool TieneCapacidadDisponible => CupoOcupado < CupoMaximo;
    }
}
