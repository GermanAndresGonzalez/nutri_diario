using System;
using NutriDiario.Dominio.Enumeraciones;

namespace NutriDiario.Dominio.Entidades
{
    /// <summary>
    /// Restriccion impuesta por la dieta. Los campos opcionales se completan
    /// segun el tipo de restriccion; el resto queda en nulo.
    /// </summary>
    public class Restriccion : EntidadBase
    {
        /// <summary>
        /// Identificador de la dieta a la que pertenece la restriccion.
        /// </summary>
        public int DietaId { get; set; }

        /// <summary>
        /// Tipo de restriccion que se define.
        /// </summary>
        public TipoRestriccion Tipo { get; set; }

        /// <summary>
        /// Descripcion de la restriccion tal como la indico el nutricionista.
        /// </summary>
        public string Descripcion { get; set; }

        /// <summary>
        /// Alimento afectado por la restriccion; opcional.
        /// </summary>
        public int? AlimentoId { get; set; }

        /// <summary>
        /// Grupo alimentario afectado por la restriccion; opcional.
        /// </summary>
        public GrupoAlimentario? Grupo { get; set; }

        /// <summary>
        /// Preparacion no permitida; opcional.
        /// </summary>
        public Preparacion? Preparacion { get; set; }

        /// <summary>
        /// Tipo de comida afectado por la restriccion; opcional.
        /// </summary>
        public TipoComida? TipoComida { get; set; }

        /// <summary>
        /// Hora desde la que rige la restriccion horaria; opcional.
        /// </summary>
        public TimeSpan? HoraDesde { get; set; }

        /// <summary>
        /// Hora hasta la que rige la restriccion horaria; opcional.
        /// </summary>
        public TimeSpan? HoraHasta { get; set; }

        /// <summary>
        /// Cantidad maxima de consumos permitidos por semana; opcional.
        /// </summary>
        public int? MaximoPorSemana { get; set; }

        /// <summary>
        /// Inicializa una nueva instancia de la restriccion.
        /// </summary>
        public Restriccion()
        {
        }
    }
}
