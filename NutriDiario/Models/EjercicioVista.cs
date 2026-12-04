namespace NutriDiario.Modelos
{
    /// <summary>
    /// Ejercicio listo para mostrar en el resumen del dia.
    /// </summary>
    public class EjercicioVista
    {
        /// <summary>
        /// Nombre del tipo de ejercicio.
        /// </summary>
        public string TipoTexto { get; set; }

        /// <summary>
        /// Duracion en minutos.
        /// </summary>
        public string DuracionTexto { get; set; }
    }
}
