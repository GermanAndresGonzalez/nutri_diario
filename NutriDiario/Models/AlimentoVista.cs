namespace NutriDiario.Modelos
{
    /// <summary>
    /// Alimento del catalogo listo para mostrar.
    /// </summary>
    public class AlimentoVista
    {
        /// <summary>
        /// Nombre del alimento.
        /// </summary>
        public string Nombre { get; set; }

        /// <summary>
        /// Grupo alimentario.
        /// </summary>
        public string GrupoTexto { get; set; }

        /// <summary>
        /// HTML del chip de clasificacion.
        /// </summary>
        public string ClasificacionHtml { get; set; }
    }
}
