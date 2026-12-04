using System;
using System.Collections.Generic;
using NutriDiario.Dominio.Enumeraciones;

namespace NutriDiario.Dominio.Entidades
{
    /// <summary>
    /// Protocolo de distribucion de comidas de una dieta: horarios fijos, ayuno
    /// intermitente o esquema libre.
    /// </summary>
    public class Protocolo : EntidadBase
    {
        /// <summary>
        /// Identificador de la dieta a la que pertenece el protocolo.
        /// </summary>
        public int DietaId { get; set; }

        /// <summary>
        /// Tipo de protocolo aplicado.
        /// </summary>
        public TipoProtocolo Tipo { get; set; }

        /// <summary>
        /// Nombre descriptivo del protocolo.
        /// </summary>
        public string Nombre { get; set; }

        /// <summary>
        /// Hora de inicio de la ventana de alimentacion; solo aplica al ayuno intermitente.
        /// </summary>
        public TimeSpan? VentanaInicio { get; set; }

        /// <summary>
        /// Hora de fin de la ventana de alimentacion; solo aplica al ayuno intermitente.
        /// </summary>
        public TimeSpan? VentanaFin { get; set; }

        /// <summary>
        /// Horarios de comida definidos por el protocolo (se usan con horarios fijos).
        /// </summary>
        public List<HorarioComida> Horarios { get; set; }

        /// <summary>
        /// Inicializa una nueva instancia del protocolo con su coleccion de horarios vacia.
        /// </summary>
        public Protocolo()
        {
            Horarios = new List<HorarioComida>();
        }

        /// <summary>
        /// Cantidad de horas de la ventana de alimentacion. Si la ventana cruza la
        /// medianoche se suman 24 horas. Es nula cuando falta la hora de inicio o de fin.
        /// </summary>
        public decimal? DuracionVentanaHoras
        {
            get
            {
                if (!VentanaInicio.HasValue || !VentanaFin.HasValue)
                {
                    return null;
                }

                TimeSpan diferencia = VentanaFin.Value - VentanaInicio.Value;

                if (diferencia < TimeSpan.Zero)
                {
                    diferencia = diferencia.Add(TimeSpan.FromHours(24));
                }

                return (decimal)diferencia.Ticks / TimeSpan.TicksPerHour;
            }
        }

        /// <summary>
        /// Cantidad de horas de ayuno objetivo, calculada como 24 menos la duracion
        /// de la ventana de alimentacion. Es nula si no se puede calcular la ventana.
        /// </summary>
        public decimal? HorasAyunoObjetivo
        {
            get
            {
                if (!DuracionVentanaHoras.HasValue)
                {
                    return null;
                }

                return 24m - DuracionVentanaHoras.Value;
            }
        }
    }
}
