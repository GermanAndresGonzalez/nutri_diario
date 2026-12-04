namespace NutriDiario.Dominio.Enumeraciones
{
    /// <summary>
    /// Intensidad con la que se realizo el ejercicio.
    /// Los valores se guardan como int en la base de datos.
    /// </summary>
    public enum IntensidadEjercicio
    {
        /// <summary>
        /// Intensidad baja.
        /// </summary>
        Baja = 1,
        /// <summary>
        /// Intensidad media.
        /// </summary>
        Media = 2,
        /// <summary>
        /// Intensidad alta.
        /// </summary>
        Alta = 3,
    }
}
