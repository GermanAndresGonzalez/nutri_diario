using System;
using System.Collections.Generic;
using NutriDiario.Dominio.Enumeraciones;

namespace NutriDiario.Dominio.Entidades
{
    /// <summary>
    /// Evaluacion del cumplimiento de una comida registrada en el diario, con el
    /// detalle de cada regla evaluada.
    /// </summary>
    public class EvaluacionComida : EntidadBase
    {
        /// <summary>
        /// Identificador del registro de comida evaluado.
        /// </summary>
        public int RegistroComidaId { get; set; }

        /// <summary>
        /// Resultado general de la evaluacion de la comida.
        /// </summary>
        public ResultadoCumplimiento ResultadoGeneral { get; set; }

        /// <summary>
        /// Fecha y hora en que se realizo la evaluacion.
        /// </summary>
        public DateTime FechaEvaluacion { get; set; }

        /// <summary>
        /// Detalle de las reglas y restricciones evaluadas.
        /// </summary>
        public List<EvaluacionRegla> Detalles { get; set; }

        /// <summary>
        /// Inicializa una nueva instancia de la evaluacion con su detalle vacio.
        /// </summary>
        public EvaluacionComida()
        {
            Detalles = new List<EvaluacionRegla>();
        }
    }
}
