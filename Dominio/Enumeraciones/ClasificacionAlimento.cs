namespace NutriDiario.Dominio.Enumeraciones
{
    /// <summary>
    /// Clasificacion del alimento segun la dieta indicada.
    /// Los valores se guardan como int en la base de datos.
    /// </summary>
    public enum ClasificacionAlimento
    {
        /// <summary>
        /// Sin clasificar.
        /// </summary>
        SinClasificar = 0,
        /// <summary>
        /// Recomendado por la dieta.
        /// </summary>
        Recomendado = 1,
        /// <summary>
        /// Neutro, ni recomendado ni desaconsejado.
        /// </summary>
        Neutro = 2,
        /// <summary>
        /// No deseable para la dieta.
        /// </summary>
        NoDeseable = 3,
    }
}
