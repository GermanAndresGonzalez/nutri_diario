namespace NutriDiario.Dominio.Enumeraciones
{
    /// <summary>
    /// Grupo al que pertenece un alimento dentro del plan.
    /// Los valores se guardan como int en la base de datos.
    /// </summary>
    public enum GrupoAlimentario
    {
        /// <summary>
        /// Verduras verdes.
        /// </summary>
        VerduraVerde = 1,
        /// <summary>
        /// Proteinas.
        /// </summary>
        Proteina = 2,
        /// <summary>
        /// Almidones e hidratos de carbono.
        /// </summary>
        Almidon = 3,
        /// <summary>
        /// Grasas.
        /// </summary>
        Grasa = 4,
        /// <summary>
        /// Frutas.
        /// </summary>
        Fruta = 5,
        /// <summary>
        /// Lacteos.
        /// </summary>
        Lacteo = 6,
        /// <summary>
        /// Dulces.
        /// </summary>
        Dulce = 7,
        /// <summary>
        /// Cualquier otro grupo.
        /// </summary>
        Otro = 8,
        /// <summary>
        /// Bebidas sin alcohol (agua, infusiones, jugos, gaseosas).
        /// </summary>
        Bebida = 9,
        /// <summary>
        /// Bebidas alcoholicas.
        /// </summary>
        BebidaAlcoholica = 10,
    }
}
