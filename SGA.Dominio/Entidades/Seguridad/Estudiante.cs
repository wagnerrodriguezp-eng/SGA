using SGA.Dominio.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SGA.Dominio.Entidades.Seguridad
{
    [Table("Estudiantes", Schema = "Seguridad")]
    public sealed class Estudiante : Persona<int>
    {
        [Column("EstudianteId")]
        [Key]
        public override int Id { get; set; }

        public string? Matricula { get; set; }
        public string? Carrera { get; set; }
        public bool Activo { get; set; }
    }
}
