using System;
using NutriDiario.Dominio.Enumeraciones;

namespace NutriDiario.Dominio.Entidades
{
    /// <summary>
    /// Resultado calculado del cumplimiento del ayuno de un dia. Por ahora es un
    /// objeto de calculo y no se persiste.
    /// </summary>
    public class EvaluacionAyuno : EntidadBase
    {
        /// <summary>
        /// Fecha del dia evaluado. Se interpreta solo la parte de fecha.
        /// </summary>
        public DateTime Fecha { get; set; }

        /// <summary>
        /// Identificador del protocolo de ayuno contra el que se evaluo.
        /// </summary>
        public int ProtocoloId { get; set; }

        /// <summary>
        /// Indica si el usuario respeto la ventana de alimentacion del protocolo.
        /// </summary>
        public bool VentanaRespetada { get; set; }

        /// <summary>
        /// Cantidad de horas de ayuno efectivamente cumplidas.
        /// </summary>
        public decimal HorasAyunoReales { get; set; }

        /// <summary>
        /// Cantidad de horas de ayuno objetivo del protocolo.
        /// </summary>
        public decimal HorasAyunoObjetivo { get; set; }

        /// <summary>
        /// Resultado del cumplimiento del ayuno.
        /// </summary>
        public ResultadoCumplimiento Resultado { get; set; }

        /// <summary>
        /// Mensaje explicativo del resultado.
        /// </summary>
        public string Mensaje { get; set; }

        /// <summary>
        /// Inicializa una nueva instancia de la evaluacion de ayuno.
        /// </summary>
        public EvaluacionAyuno()
        {
        }
    }
}
