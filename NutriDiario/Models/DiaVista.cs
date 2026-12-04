namespace NutriDiario.Modelos
{
    /// <summary>
    /// Dia del historial.
    /// </summary>
    public class DiaVista
    {
        /// <summary>
        /// Fecha corta del dia.
        /// </summary>
        public string FechaTexto { get; set; }

        /// <summary>
        /// Link al detalle del dia.
        /// </summary>
        public string Link { get; set; }

        /// <summary>
        /// Porcentaje de cumplimiento o guion.
        /// </summary>
        public string PorcentajeTexto { get; set; }

        /// <summary>
        /// Cantidad de comidas del dia.
        /// </summary>
        public string DetalleTexto { get; set; }

        /// <summary>
        /// Clase CSS del semaforo del dia.
        /// </summary>
        public string ClaseDia { get; set; }
    }
}
