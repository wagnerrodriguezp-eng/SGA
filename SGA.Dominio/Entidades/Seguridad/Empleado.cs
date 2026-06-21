using SGA.Dominio.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SGA.Dominio.Entidades.Seguridad
{
    [Table("Empleados", Schema = "Seguridad")]
    public sealed class Empleado : Persona<int>
    {
        [Column("EmpleadoId")]
        [Key]
        public override int Id { get; set; }

        public string? CodigoEmpleado { get; set; }
        public string? Departamento { get; set; }
        public bool Activo { get; set; }
    }
}
