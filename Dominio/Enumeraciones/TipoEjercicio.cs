namespace NutriDiario.Dominio.Enumeraciones
{
    /// <summary>
    /// Tipo de actividad fisica registrada en el diario.
    /// Los valores se guardan como int en la base de datos.
    /// </summary>
    public enum TipoEjercicio
    {
        /// <summary>
        /// Caminata.
        /// </summary>
        Caminata = 1,
        /// <summary>
        /// Gimnasio.
        /// </summary>
        Gimnasio = 2,
        /// <summary>
        /// Bicicleta.
        /// </summary>
        Bicicleta = 3,
        /// <summary>
        /// Natacion.
        /// </summary>
        Natacion = 4,
        /// <summary>
        /// Otro tipo de ejercicio.
        /// </summary>
        Otro = 5,
    }
}
