using SGA.Dominio.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SGA.Dominio.Entidades.Transporte
{
    [Table("Rutas", Schema = "Transporte")]
    public sealed class Ruta : EntidadBase<int>
    {
        [Column("RutaId")]
        [Key]
        public override int Id { get; set; }

        public string? Nombre { get; set; }
        public string? Origen { get; set; }
        public string? Destino { get; set; }
        public bool Activa { get; set; }
    }
}
