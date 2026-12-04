using NutriDiario.Dominio.Enumeraciones;

namespace NutriDiario.Datos.Consultas
{
    /// <summary>
    /// Resultado de la consulta de consumo por grupo alimentario: cantidad de
    /// items ingeridos de un grupo en un periodo.
    /// </summary>
    public class ConsumoPorGrupo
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
        public ConsumoPorGrupo()
        {
        }
    }
}