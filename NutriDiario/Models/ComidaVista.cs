using System.Collections.Generic;

namespace NutriDiario.Modelos
{
    /// <summary>
    /// Comida del dia lista para mostrar en la vista Hoy.
    /// </summary>
    public class ComidaVista
    {
        /// <summary>
        /// Identificador del registro.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Hora de inicio y fin: "12:15 – 12:45".
        /// </summary>
        public string HoraTexto { get; set; }

        /// <summary>
        /// Tipo de comida.
        /// </summary>
        public string TipoTexto { get; set; }

        /// <summary>
        /// Cantidad de porciones.
        /// </summary>
        public string PorcionesTexto { get; set; }

        /// <summary>
        /// Comentarios del usuario.
        /// </summary>
        public string Comentarios { get; set; }

        /// <summary>
        /// HTML del semaforo general.
        /// </summary>
        public string Semaforo { get; set; }

        /// <summary>
        /// Items de la comida.
        /// </summary>
        public IList<ItemVista> Items { get; set; }

        /// <summary>
        /// Detalles de la evaluacion.
        /// </summary>
        public IList<DetalleVista> Detalles { get; set; }

        /// <summary>
        /// Inicializa una nueva instancia con las colecciones vacias.
        /// </summary>
        public ComidaVista()
        {
            Items = new List<ItemVista>();
            Detalles = new List<DetalleVista>();
        }
    }
}
