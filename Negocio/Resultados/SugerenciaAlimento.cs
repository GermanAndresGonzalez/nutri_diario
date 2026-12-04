using NutriDiario.Dominio.Enumeraciones;

namespace NutriDiario.Negocio.Resultados
{
    /// <summary>
    /// Sugerencia de grupo alimentario para un alimento escrito por el usuario.
    /// </summary>
    public class SugerenciaAlimento
    {
        /// <summary>
        /// Grupo alimentario sugerido.
        /// </summary>
        public GrupoAlimentario Grupo { get; set; }

        /// <summary>
        /// Identificador del alimento del catalogo que origino la sugerencia; null si no hay.
        /// </summary>
        public int? AlimentoId { get; set; }

        /// <summary>
        /// Nombre del alimento encontrado en el catalogo.
        /// </summary>
        public string Nombre { get; set; }

        /// <summary>
        /// Inicializa una nueva instancia de la sugerencia.
        /// </summary>
        public SugerenciaAlimento()
        {
        }
    }
}
