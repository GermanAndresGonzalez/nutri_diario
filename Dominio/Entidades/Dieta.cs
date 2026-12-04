using System;
using System.Collections.Generic;

namespace NutriDiario.Dominio.Entidades
{
    /// <summary>
    /// Dieta cargada por el usuario a partir de las indicaciones de su
    /// nutricionista. Contiene los protocolos, las reglas de composicion y las
    /// restricciones que se evaluaran contra el diario alimentario.
    /// </summary>
    public class Dieta : EntidadUsuario
    {
        /// <summary>
        /// Nombre con el que el usuario identifica la dieta.
        /// </summary>
        public string Nombre { get; set; }

        /// <summary>
        /// Nombre del profesional que indico la dieta.
        /// </summary>
        public string Nutricionista { get; set; }

        /// <summary>
        /// Fecha de inicio de la vigencia de la dieta. Se interpreta solo la parte de fecha.
        /// </summary>
        public DateTime FechaInicio { get; set; }

        /// <summary>
        /// Fecha de finalizacion de la vigencia de la dieta; nula si no tiene vencimiento.
        /// Se interpreta solo la parte de fecha.
        /// </summary>
        public DateTime? FechaFin { get; set; }

        /// <summary>
        /// Observaciones generales indicadas por el nutricionista.
        /// </summary>
        public string Observaciones { get; set; }

        /// <summary>
        /// Indica si la dieta es la que el usuario tiene activa actualmente.
        /// </summary>
        public bool Activa { get; set; }

        /// <summary>
        /// Protocolos de distribucion de comidas definidos por la dieta.
        /// </summary>
        public List<Protocolo> Protocolos { get; set; }

        /// <summary>
        /// Reglas de composicion esperadas para cada comida y grupo alimentario.
        /// </summary>
        public List<ReglaComposicion> Reglas { get; set; }

        /// <summary>
        /// Restricciones que la dieta impone sobre alimentos, preparaciones, horarios o frecuencias.
        /// </summary>
        public List<Restriccion> Restricciones { get; set; }

        /// <summary>
        /// Inicializa una nueva instancia de la dieta con sus colecciones vacias.
        /// </summary>
        public Dieta()
        {
            Protocolos = new List<Protocolo>();
            Reglas = new List<ReglaComposicion>();
            Restricciones = new List<Restriccion>();
        }

        /// <summary>
        /// Indica si la dieta esta vigente en la fecha indicada. Se comparan solo
        /// las partes de fecha; una fecha de fin nula significa que no vence.
        /// </summary>
        /// <param name="fecha">Fecha a comprobar.</param>
        /// <returns>True si la fecha cae dentro del periodo de vigencia.</returns>
        public bool EstaVigente(DateTime fecha)
        {
            DateTime dia = fecha.Date;

            if (dia < FechaInicio.Date)
            {
                return false;
            }

            return !FechaFin.HasValue || dia <= FechaFin.Value.Date;
        }
    }
}
