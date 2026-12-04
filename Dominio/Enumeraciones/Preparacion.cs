namespace NutriDiario.Dominio.Enumeraciones
{
    /// <summary>
    /// Forma de preparacion de un alimento.
    /// Los valores se guardan como int en la base de datos.
    /// </summary>
    public enum Preparacion
    {
        /// <summary>
        /// Hervido.
        /// </summary>
        Hervido = 1,
        /// <summary>
        /// Grillado.
        /// </summary>
        Grillado = 2,
        /// <summary>
        /// Frito.
        /// </summary>
        Frito = 3,
        /// <summary>
        /// Cocinado al horno.
        /// </summary>
        Horno = 4,
        /// <summary>
        /// Consumido crudo.
        /// </summary>
        Crudo = 5,
        /// <summary>
        /// Otra preparacion.
        /// </summary>
        Otro = 6,
    }
}
