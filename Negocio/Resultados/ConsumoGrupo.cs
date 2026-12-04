using NutriDiario.Dominio.Enumeraciones;

namespace NutriDiario.Negocio.Resultados
{
    /// <summary>
    /// Cantidad de items consumidos de un grupo alimentario.
    /// </summary>
    public class ConsumoGrupo
    {
        /// <summary>
        /// Grupo alimentario contabilizado.
        /// </summary>
        public GrupoAlimentario Grupo { get; set; }

        /// <summary>
        /// Cantidad de items ingeridos del grupo.
        /// </summary>
        public int Cantidad { get; set; }

        /// <summary>
        /// Inicializa una nueva instancia del resultado.
        /// </summary>
        public ConsumoGrupo()
        {
        }
    }
}
