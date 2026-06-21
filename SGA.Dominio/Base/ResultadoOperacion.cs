namespace SGA.Dominio.Base
{
    /// <summary>
    /// Envoltorio estándar para el resultado de las operaciones de los repositorios y servicios.
    /// </summary>
    public class ResultadoOperacion
    {
        public ResultadoOperacion()
        {
            this.Exito = true;
        }

        public bool Exito { get; set; }
        public string? Mensaje { get; set; }
        public dynamic? Datos { get; set; }
    }
}
