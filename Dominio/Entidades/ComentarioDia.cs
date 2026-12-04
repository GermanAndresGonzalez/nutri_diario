using System;

namespace NutriDiario.Dominio.Entidades
{
    /// <summary>
    /// Comentario libre del usuario asociado a un dia del diario.
    /// </summary>
    public class ComentarioDia : EntidadUsuario
    {
        /// <summary>
        /// Fecha del dia al que corresponde el comentario. Se interpreta solo la parte de fecha.
        /// </summary>
        public DateTime Fecha { get; set; }

        /// <summary>
        /// Texto del comentario.
        /// </summary>
        public string Texto { get; set; }

        /// <summary>
        /// Inicializa una nueva instancia del comentario del dia.
        /// </summary>
        public ComentarioDia()
        {
        }
    }
}
