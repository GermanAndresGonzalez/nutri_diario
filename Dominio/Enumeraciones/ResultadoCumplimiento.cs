namespace NutriDiario.Dominio.Enumeraciones
{
    /// <summary>
    /// Resultado de evaluar una regla, una comida o un dia.
    /// Los valores se guardan como int en la base de datos.
    /// </summary>
    public enum ResultadoCumplimiento
    {
        /// <summary>
        /// No cumple.
        /// </summary>
        NoCumple = 0,
        /// <summary>
        /// Cumplimiento parcial.
        /// </summary>
        Parcial = 1,
        /// <summary>
        /// Cumple.
        /// </summary>
        Cumple = 2,
    }
}
