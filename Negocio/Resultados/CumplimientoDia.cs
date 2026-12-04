using System;

namespace NutriDiario.Negocio.Resultados
{
    /// <summary>
    /// Cumplimiento de un dia con el detalle de los resultados.
    /// </summary>
    public class CumplimientoDia
    {
        /// <summary>
        /// Fecha del dia.
        /// </summary>
        public DateTime Fecha { get; set; }

        /// <summary>
        /// Cantidad de comidas evaluadas en el dia.
        /// </summary>
        public int Total { get; set; }

        /// <summary>
        /// Cantidad de comidas que cumplieron.
        /// </summary>
        public int Cumple { get; set; }

        /// <summary>
        /// Cantidad de comidas con cumplimiento parcial.
        /// </summary>
        public int Parcial { get; set; }

        /// <summary>
        /// Cantidad de comidas que no cumplieron.
        /// </summary>
        public int NoCumple { get; set; }

        /// <summary>
        /// Porcentaje de cumplimiento del dia (0 a 100).
        /// </summary>
        public int Porcentaje { get; set; }

        /// <summary>
        /// Inicializa una nueva instancia del resultado.
        /// </summary>
        public CumplimientoDia()
        {
        }
    }
}
