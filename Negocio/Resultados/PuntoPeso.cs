using System;

namespace NutriDiario.Negocio.Resultados
{
    /// <summary>
    /// Punto de la evolucion del peso.
    /// </summary>
    public class PuntoPeso
    {
        /// <summary>
        /// Fecha del registro.
        /// </summary>
        public DateTime Fecha { get; set; }

        /// <summary>
        /// Peso registrado, en kilogramos.
        /// </summary>
        public decimal PesoKg { get; set; }

        /// <summary>
        /// Inicializa una nueva instancia del punto.
        /// </summary>
        public PuntoPeso()
        {
        }
    }
}
