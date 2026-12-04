using NutriDiario.Dominio.Enumeraciones;

namespace NutriDiario.Dominio.Entidades
{
    /// <summary>
    /// Regla de composicion de una comida: porcentaje esperado de un grupo
    /// alimentario dentro del plato. Hay una fila por tipo de comida y grupo.
    /// </summary>
    public class ReglaComposicion : EntidadBase
    {
        /// <summary>
        /// Identificador de la dieta a la que pertenece la regla.
        /// </summary>
        public int DietaId { get; set; }

        /// <summary>
        /// Tipo de comida al que aplica la regla; nulo si aplica a todas las comidas.
        /// </summary>
        public TipoComida? TipoComida { get; set; }

        /// <summary>
        /// Grupo alimentario al que se refiere la regla.
        /// </summary>
        public GrupoAlimentario Grupo { get; set; }

        /// <summary>
        /// Porcentaje del plato que deberia ocupar el grupo alimentario.
        /// </summary>
        public decimal PorcentajeObjetivo { get; set; }

        /// <summary>
        /// Diferencia porcentual admitida respecto del objetivo.
        /// </summary>
        public decimal ToleranciaPorcentual { get; set; }

        /// <summary>
        /// Modo en que se mide el cumplimiento de la regla.
        /// </summary>
        public ModoMedicion Modo { get; set; }

        /// <summary>
        /// Inicializa una nueva instancia de la regla de composicion.
        /// </summary>
        public ReglaComposicion()
        {
        }
    }
}
