using SGA.Dominio.Base;
using SGA.Dominio.Enumeraciones;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SGA.Dominio.Entidades.Operaciones
{
    [Table("Incidencias", Schema = "Operaciones")]
    public sealed class Incidencia : EntidadBase<int>
    {
        [Column("IncidenciaId")]
        [Key]
        public override int Id { get; set; }

        public int ViajeId { get; set; }
        public int ConductorId { get; set; }
        public TipoIncidencia Tipo { get; set; }
        public string? Descripcion { get; set; }
        public DateTime FechaHora { get; set; }
    }
}
