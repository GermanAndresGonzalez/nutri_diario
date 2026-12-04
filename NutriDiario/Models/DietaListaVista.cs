namespace NutriDiario.Modelos
{
    /// <summary>
    /// Dieta del listado de historial.
    /// </summary>
    public class DietaListaVista
    {
        /// <summary>
        /// Identificador de la dieta.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Nombre de la dieta.
        /// </summary>
        public string Nombre { get; set; }

        /// <summary>
        /// HTML del chip de dieta activa (vacio si no lo esta).
        /// </summary>
        public string ChipActiva { get; set; }

        /// <summary>
        /// Periodo de vigencia.
        /// </summary>
        public string FechasTexto { get; set; }

        /// <summary>
        /// Cantidad de protocolos, reglas y restricciones.
        /// </summary>
        public string ResumenTexto { get; set; }
    }
}
