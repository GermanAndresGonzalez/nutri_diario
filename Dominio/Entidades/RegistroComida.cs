using System;
using System.Collections.Generic;
using NutriDiario.Dominio.Enumeraciones;

namespace NutriDiario.Dominio.Entidades
{
    /// <summary>
    /// Registro del diario alimentario: una comida que el usuario efectivamente
    /// consumio, con los items ingeridos y su evaluacion.
    /// </summary>
    public class RegistroComida : EntidadUsuario
    {
        /// <summary>
        /// Identificador de la dieta vigente al momento del registro; nulo si no habia dieta.
        /// </summary>
        public int? DietaId { get; set; }

        /// <summary>
        /// Tipo de comida registrada.
        /// </summary>
        public TipoComida TipoComida { get; set; }

        /// <summary>
        /// Fecha y hora de inicio de la comida.
        /// </summary>
        public DateTime Inicio { get; set; }

        /// <summary>
        /// Fecha y hora de fin de la comida; nula mientras no se haya cerrado.
        /// </summary>
        public DateTime? Fin { get; set; }

        /// <summary>
        /// Cantidad de porciones consumidas; admite medias porciones (0,5, 1, 1,5...).
        /// </summary>
        public decimal Porciones { get; set; }

        /// <summary>
        /// Comentarios libres del usuario sobre la comida.
        /// </summary>
        public string Comentarios { get; set; }

        /// <summary>
        /// Alimentos efectivamente ingeridos en la comida.
        /// </summary>
        public List<ItemIngerido> Items { get; set; }

        /// <summary>
        /// Evaluacion de cumplimiento de la comida; puede ser nula si todavia no se evaluo.
        /// </summary>
        public EvaluacionComida Evaluacion { get; set; }

        /// <summary>
        /// Inicializa una nueva instancia del registro con su coleccion de items vacia.
        /// </summary>
        public RegistroComida()
        {
            Items = new List<ItemIngerido>();
        }

        /// <summary>
        /// Duracion de la comida en minutos; nula si todavia no se registro la hora de fin.
        /// </summary>
        public int? DuracionMinutos
        {
            get
            {
                if (!Fin.HasValue)
                {
                    return null;
                }

                return (int)(Fin.Value - Inicio).TotalMinutes;
            }
        }
    }
}
