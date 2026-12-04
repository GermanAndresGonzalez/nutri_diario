namespace NutriDiario.Modelos
{
    /// <summary>
    /// Fila del listado de ejercicios.
    /// </summary>
    public class EjercicioListaVista
    {
        /// <summary>
        /// Identificador del ejercicio.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Fecha del ejercicio.
        /// </summary>
        public string FechaTexto { get; set; }

        /// <summary>
        /// Tipo de ejercicio.
        /// </summary>
        public string TipoTexto { get; set; }

        /// <summary>
        /// Duracion en minutos.
        /// </summary>
        public string DuracionTexto { get; set; }

        /// <summary>
        /// Intensidad.
        /// </summary>
        public string IntensidadTexto { get; set; }

        /// <summary>
        /// Comentario del usuario.
        /// </summary>
        public string Comentario { get; set; }
    }
}
