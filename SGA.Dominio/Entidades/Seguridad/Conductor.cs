using SGA.Dominio.Base;
using SGA.Dominio.Enumeraciones;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SGA.Dominio.Entidades.Seguridad
{
    [Table("Conductores", Schema = "Seguridad")]
    public sealed class Conductor : Persona<int>
    {
        [Column("ConductorId")]
        [Key]
        public override int Id { get; set; }

        public string? NumeroLicencia { get; set; }
        public DateTime FechaVencimientoLicencia { get; set; }
        public EstatusConductor Estatus { get; set; }
    }
}
