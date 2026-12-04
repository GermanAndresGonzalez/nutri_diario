namespace NutriDiario.Modelos
{
    /// <summary>
    /// Fila del listado de peso.
    /// </summary>
    public class PesoVista
    {
        /// <summary>
        /// Fecha del registro.
        /// </summary>
        public string FechaTexto { get; set; }

        /// <summary>
        /// Peso con unidad.
        /// </summary>
        public string PesoTexto { get; set; }

        /// <summary>
        /// Nota del registro.
        /// </summary>
        public string Nota { get; set; }
    }
}
