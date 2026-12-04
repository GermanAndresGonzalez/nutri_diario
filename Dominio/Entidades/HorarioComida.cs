using System;
using NutriDiario.Dominio.Enumeraciones;

namespace NutriDiario.Dominio.Entidades
{
    /// <summary>
    /// Horario previsto para un tipo de comida dentro de un protocolo de horarios fijos.
    /// </summary>
    public class HorarioComida : EntidadBase
    {
        /// <summary>
        /// Identificador del protocolo al que pertenece el horario.
        /// </summary>
        public int ProtocoloId { get; set; }

        /// <summary>
        /// Tipo de comida al que corresponde el horario.
        /// </summary>
        public TipoComida TipoComida { get; set; }

        /// <summary>
        /// Hora del dia prevista para la comida.
        /// </summary>
        public TimeSpan Hora { get; set; }

        /// <summary>
        /// Minutos de diferencia admitidos respecto de la hora prevista.
        /// </summary>
        public int ToleranciaMinutos { get; set; }

        /// <summary>
        /// Inicializa una nueva instancia del horario de comida.
        /// </summary>
        public HorarioComida()
        {
        }
    }
}
