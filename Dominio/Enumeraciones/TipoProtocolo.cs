namespace NutriDiario.Dominio.Enumeraciones
{
    /// <summary>
    /// Estrategia de distribucion de las comidas indicada en la dieta.
    /// Los valores se guardan como int en la base de datos.
    /// </summary>
    public enum TipoProtocolo
    {
        /// <summary>
        /// Horarios fijos por tipo de comida.
        /// </summary>
        HorariosFijos = 1,
        /// <summary>
        /// Ayuno intermitente con ventana horaria de alimentacion.
        /// </summary>
        AyunoIntermitente = 2,
        /// <summary>
        /// Sin horarios ni ventana definidos.
        /// </summary>
        Libre = 3,
    }
}
