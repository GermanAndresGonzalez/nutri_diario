namespace NutriDiario.Dominio.Enumeraciones
{
    /// <summary>
    /// Forma en que se mide el cumplimiento de una regla de composicion.
    /// Los valores se guardan como int en la base de datos.
    /// </summary>
    public enum ModoMedicion
    {
        /// <summary>
        /// Estimacion visual de la porcion del plato.
        /// </summary>
        Visual = 1,
        /// <summary>
        /// Medicion por cantidad o porcentaje.
        /// </summary>
        Cantidad = 2,
    }
}
