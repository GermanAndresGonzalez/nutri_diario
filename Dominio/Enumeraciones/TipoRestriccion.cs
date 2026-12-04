namespace NutriDiario.Dominio.Enumeraciones
{
    /// <summary>
    /// Tipo de restriccion que la dieta impone sobre la alimentacion.
    /// Los valores se guardan como int en la base de datos.
    /// </summary>
    public enum TipoRestriccion
    {
        /// <summary>
        /// Alimento prohibido.
        /// </summary>
        AlimentoProhibido = 1,
        /// <summary>
        /// Alimento permitido con limites.
        /// </summary>
        AlimentoLimitado = 2,
        /// <summary>
        /// Preparacion no permitida.
        /// </summary>
        PreparacionNoPermitida = 3,
        /// <summary>
        /// Restriccion de horario.
        /// </summary>
        Horario = 4,
        /// <summary>
        /// Frecuencia maxima de consumo por semana.
        /// </summary>
        FrecuenciaMaximaSemanal = 5,
    }
}
