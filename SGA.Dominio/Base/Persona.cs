namespace SGA.Dominio.Base
{
    /// <summary>
    /// Base para todos los usuarios del sistema (estudiante, empleado, conductor, administrador).
    /// </summary>
    public abstract class Persona<TTipo> : EntidadBase<TTipo>
    {
        public string? Nombres { get; set; }
        public string? Apellidos { get; set; }
        public string? Cedula { get; set; }
        public string? Correo { get; set; }
        public string? Telefono { get; set; }
    }
}
