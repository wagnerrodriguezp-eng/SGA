using SGA.Dominio.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SGA.Dominio.Entidades.Acceso
{
    [Table("TarjetasRecargables", Schema = "Acceso")]
    public sealed class TarjetaRecargable : EntidadBase<int>, IAutorizacion
    {
        [Column("TarjetaRecargableId")]
        [Key]
        public override int Id { get; set; }

        public int UsuarioId { get; set; }
        public DateTime FechaEmision { get; set; }
        public bool Activa { get; set; }
        public string? NumeroTarjeta { get; set; }
        public int Saldo { get; set; }

        public bool EsValida() => Activa && Saldo > 0;
    }
}
