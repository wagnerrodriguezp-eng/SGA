namespace SGA.Modelo.Modelos
{
    /// <summary>Proyección de un registro de uso con el viaje asociado.</summary>
    public class ModeloRegistroUsoDetalle
    {
        public int RegistroUsoId { get; set; }
        public int UsuarioId { get; set; }
        public int ViajeId { get; set; }
        public DateTime FechaHora { get; set; }
        public string? Resultado { get; set; }
    }
}
