using System;

namespace NutriDiario.Negocio.Resultados
{
    /// <summary>
    /// Cumplimiento de una semana (lunes a domingo) para el grafico semanal.
    /// </summary>
    public class CumplimientoSemanal
    {
        /// <summary>
        /// Lunes de la semana.
        /// </summary>
        public DateTime InicioSemana { get; set; }

        /// <summary>
        /// Domingo de la semana.
        /// </summary>
        public DateTime FinSemana { get; set; }

        /// <summary>
        /// Cantidad de comidas evaluadas en la semana.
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
        /// Porcentaje de cumplimiento de la semana (0 a 100).
        /// </summary>
        public int Porcentaje { get; set; }

        /// <summary>
        /// Inicializa una nueva instancia del resultado.
        /// </summary>
        public CumplimientoSemanal()
        {
        }
    }
}
