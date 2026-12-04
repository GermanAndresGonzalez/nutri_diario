using NutriDiario.Dominio.Enumeraciones;

namespace NutriDiario.Dominio.Entidades
{
    /// <summary>
    /// Alimento concreto que se consumio dentro de una comida. El nombre es texto
    /// libre, porque es el dato real registrado por el usuario.
    /// </summary>
    public class ItemIngerido : EntidadBase
    {
        /// <summary>
        /// Identificador del registro de comida al que pertenece el item.
        /// </summary>
        public int RegistroComidaId { get; set; }

        /// <summary>
        /// Nombre del alimento tal como lo escribio el usuario.
        /// </summary>
        public string Nombre { get; set; }

        /// <summary>
        /// Identificador del alimento del catalogo; nulo si no se vinculo ninguno.
        /// </summary>
        public int? AlimentoId { get; set; }

        /// <summary>
        /// Grupo alimentario del item.
        /// </summary>
        public GrupoAlimentario Grupo { get; set; }

        /// <summary>
        /// Preparacion con la que se consumio el alimento.
        /// </summary>
        public Preparacion Preparacion { get; set; }

        /// <summary>
        /// Cantidad consumida, expresada en la unidad indicada.
        /// </summary>
        public decimal Cantidad { get; set; }

        /// <summary>
        /// Unidad en la que se expresa la cantidad consumida.
        /// </summary>
        public UnidadCantidad Unidad { get; set; }

        /// <summary>
        /// Inicializa una nueva instancia del item ingerido.
        /// </summary>
        public ItemIngerido()
        {
        }
    }
}
