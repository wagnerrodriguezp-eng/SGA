using SGA.Dominio.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SGA.Dominio.Entidades.Transporte
{
    [Table("Paradas", Schema = "Transporte")]
    public sealed class Parada : EntidadBase<int>
    {
        [Column("ParadaId")]
        [Key]
        public override int Id { get; set; }

        public int RutaId { get; set; }
        public string? Nombre { get; set; }
        public string? Referencia { get; set; }
        public int Orden { get; set; }
    }
}
