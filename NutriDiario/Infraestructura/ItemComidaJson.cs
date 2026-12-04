namespace NutriDiario.Infraestructura
{
    /// <summary>
    /// Item de comida tal como lo envia el JavaScript de la pagina (JSON).
    /// Las propiedades van en minuscula para coincidir con las claves del JSON.
    /// </summary>
    public class ItemComidaJson
    {
        /// <summary>
        /// Nombre libre del alimento.
        /// </summary>
        public string nombre { get; set; }

        /// <summary>
        /// Valor del grupo alimentario.
        /// </summary>
        public int grupo { get; set; }

        /// <summary>
        /// Valor de la preparacion.
        /// </summary>
        public int preparacion { get; set; }

        /// <summary>
        /// Cantidad consumida.
        /// </summary>
        public decimal cantidad { get; set; }

        /// <summary>
        /// Valor de la unidad de cantidad.
        /// </summary>
        public int unidad { get; set; }

        /// <summary>
        /// Identificador del alimento del catalogo, si se eligio uno.
        /// </summary>
        public int? alimentoId { get; set; }
    }
}
