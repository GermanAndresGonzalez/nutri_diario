using System;
using System.Collections.Generic;
using NutriDiario.Dominio.Entidades;

namespace NutriDiario.Negocio.Resultados
{
    /// <summary>
    /// Resumen del dia para la vista principal: dieta, comidas, ayuno,
    /// comentario y ejercicios.
    /// </summary>
    public class ResumenDia
    {
        /// <summary>
        /// Fecha del dia resumido.
        /// </summary>
        public DateTime Fecha { get; set; }

        /// <summary>
        /// Dieta vigente para la fecha; null si no hay.
        /// </summary>
        public Dieta Dieta { get; set; }

        /// <summary>
        /// Inicio de la ventana de alimentacion del ayuno, si la dieta lo define.
        /// </summary>
        public TimeSpan? VentanaInicio { get; set; }

        /// <summary>
        /// Fin de la ventana de alimentacion del ayuno, si la dieta lo define.
        /// </summary>
        public TimeSpan? VentanaFin { get; set; }

        /// <summary>
        /// Reglas de composicion agrupadas por tipo de comida.
        /// </summary>
        public IList<ReglasTipoComida> Reglas { get; set; }

        /// <summary>
        /// Comidas registradas en el dia, con su evaluacion.
        /// </summary>
        public IList<RegistroComida> Comidas { get; set; }

        /// <summary>
        /// Evaluacion del ayuno del dia; null si la dieta no tiene protocolo de ayuno.
        /// </summary>
        public EvaluacionAyuno Ayuno { get; set; }

        /// <summary>
        /// Comentario del dia; null si no se escribio.
        /// </summary>
        public ComentarioDia Comentario { get; set; }

        /// <summary>
        /// Ejercicios registrados en el dia.
        /// </summary>
        public IList<Ejercicio> Ejercicios { get; set; }

        /// <summary>
        /// Inicializa una nueva instancia con las colecciones vacias.
        /// </summary>
        public ResumenDia()
        {
            Reglas = new List<ReglasTipoComida>();
            Comidas = new List<RegistroComida>();
            Ejercicios = new List<Ejercicio>();
        }
    }
}
