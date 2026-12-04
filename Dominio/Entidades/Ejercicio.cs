using System;
using NutriDiario.Dominio.Enumeraciones;

namespace NutriDiario.Dominio.Entidades
{
    /// <summary>
    /// Actividad fisica registrada en el diario.
    /// </summary>
    public class Ejercicio : EntidadUsuario
    {
        /// <summary>
        /// Fecha en la que se realizo el ejercicio. Se interpreta solo la parte de fecha.
        /// </summary>
        public DateTime Fecha { get; set; }

        /// <summary>
        /// Tipo de ejercicio realizado.
        /// </summary>
        public TipoEjercicio Tipo { get; set; }

        /// <summary>
        /// Duracion del ejercicio en minutos.
        /// </summary>
        public int DuracionMinutos { get; set; }

        /// <summary>
        /// Intensidad con la que se realizo el ejercicio.
        /// </summary>
        public IntensidadEjercicio Intensidad { get; set; }

        /// <summary>
        /// Comentarios libres del usuario sobre el ejercicio.
        /// </summary>
        public string Comentarios { get; set; }

        /// <summary>
        /// Inicializa una nueva instancia del ejercicio.
        /// </summary>
        public Ejercicio()
        {
        }
    }
}
