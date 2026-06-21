namespace SGA.Modelo.Modelos
{
    /// <summary>Proyección de una parada con el nombre de su ruta.</summary>
    public class ModeloParadaRuta
    {
        public int ParadaId { get; set; }
        public string? Parada { get; set; }
        public int Orden { get; set; }
        public string? Ruta { get; set; }
    }
}
