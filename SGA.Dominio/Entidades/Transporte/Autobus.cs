using SGA.Dominio.Base;
using SGA.Dominio.Enumeraciones;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SGA.Dominio.Entidades.Transporte
{
    [Table("Autobuses", Schema = "Transporte")]
    public sealed class Autobus : EntidadBase<int>
    {
        [Column("AutobusId")]
        [Key]
        public override int Id { get; set; }

        public string? Placa { get; set; }
        public string? Modelo { get; set; }
        public int Capacidad { get; set; }
        public EstatusAutobus Estatus { get; set; }
    }
}
