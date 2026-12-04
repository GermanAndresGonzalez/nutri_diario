using System;

namespace NutriDiario.Datos.Consultas
{
    /// <summary>
    /// Resultado de la consulta de evolucion de peso: peso registrado en una fecha.
    /// </summary>
    public class EvolucionPeso
    {
        /// <summary>
        /// Fecha del registro de peso.
        /// </summary>
        public DateTime Fecha { get; set; }

        /// <summary>
        /// Peso registrado, en kilogramos.
        /// </summary>
        public decimal PesoKg { get; set; }

        /// <summary>
        /// Inicializa una nueva instancia del resultado.
        /// </summary>
        public EvolucionPeso()
        {
        }
    }
}
