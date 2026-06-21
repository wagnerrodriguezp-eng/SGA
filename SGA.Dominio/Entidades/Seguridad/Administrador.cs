using SGA.Dominio.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SGA.Dominio.Entidades.Seguridad
{
    [Table("Administradores", Schema = "Seguridad")]
    public sealed class Administrador : Persona<int>
    {
        [Column("AdministradorId")]
        [Key]
        public override int Id { get; set; }

        public string? Cargo { get; set; }
        public string? Usuario { get; set; }
    }
}
