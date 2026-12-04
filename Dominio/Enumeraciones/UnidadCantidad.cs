namespace NutriDiario.Dominio.Enumeraciones
{
    /// <summary>
    /// Unidad en la que se expresa la cantidad de un item ingerido.
    /// Los valores se guardan como int en la base de datos.
    /// </summary>
    public enum UnidadCantidad
    {
        /// <summary>
        /// Cantidad expresada en gramos.
        /// </summary>
        Gramos = 1,
        /// <summary>
        /// Porcentaje del plato ocupado por el alimento.
        /// </summary>
        PorcentajePlato = 2,
    }
}
