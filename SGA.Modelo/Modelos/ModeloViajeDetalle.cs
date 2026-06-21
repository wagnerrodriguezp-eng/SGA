namespace SGA.Modelo.Modelos
{
    /// <summary>Proyección de un viaje con los datos de su ruta, autobús y conductor.</summary>
    public class ModeloViajeDetalle
    {
        public int ViajeId { get; set; }
        public string? Ruta { get; set; }
        public string? Placa { get; set; }
        public string? Conductor { get; set; }
        public DateTime FechaProgramada { get; set; }
        public string? Estado { get; set; }
        public int CupoMaximo { get; set; }
        public int CupoOcupado { get; set; }
    }
}
