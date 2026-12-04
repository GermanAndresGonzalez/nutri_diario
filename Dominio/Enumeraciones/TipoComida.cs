namespace NutriDiario.Dominio.Enumeraciones
{
    /// <summary>
    /// Comida del dia a la que corresponde un horario o un registro del diario.
    /// Los valores se guardan como int en la base de datos.
    /// </summary>
    public enum TipoComida
    {
        /// <summary>
        /// Desayuno.
        /// </summary>
        Desayuno = 1,
        /// <summary>
        /// Almuerzo.
        /// </summary>
        Almuerzo = 2,
        /// <summary>
        /// Merienda.
        /// </summary>
        Merienda = 3,
        /// <summary>
        /// Cena.
        /// </summary>
        Cena = 4,
        /// <summary>
        /// Colacion (ingesta liviana entre comidas).
        /// </summary>
        Colacion = 5,
    }
}
