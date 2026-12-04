using NutriDiario.Dominio.Enumeraciones;

namespace NutriDiario.Dominio.Entidades
{
    /// <summary>
    /// Resultado del contraste de una regla o restriccion contra lo registrado en
    /// el diario, junto con los valores esperados y obtenidos.
    /// </summary>
    public class EvaluacionRegla : EntidadBase
    {
        /// <summary>
        /// Identificador de la evaluacion de comida a la que pertenece el detalle.
        /// </summary>
        public int EvaluacionComidaId { get; set; }

        /// <summary>
        /// Descripcion de la regla o restriccion evaluada.
        /// </summary>
        public string Descripcion { get; set; }

        /// <summary>
        /// Resultado de la evaluacion de esta regla.
        /// </summary>
        public ResultadoCumplimiento Resultado { get; set; }

        /// <summary>
        /// Valor esperado segun la dieta, expresado como texto.
        /// </summary>
        public string ValorEsperado { get; set; }

        /// <summary>
        /// Valor realmente obtenido en el diario, expresado como texto.
        /// </summary>
        public string ValorObtenido { get; set; }

        /// <summary>
        /// Mensaje explicativo del resultado de la evaluacion.
        /// </summary>
        public string Mensaje { get; set; }

        /// <summary>
        /// Identificador de la regla de composicion evaluada; solo uno de los
        /// campos de origen tiene valor.
        /// </summary>
        public int? ReglaComposicionId { get; set; }

        /// <summary>
        /// Identificador de la restriccion evaluada; solo uno de los campos de
        /// origen tiene valor.
        /// </summary>
        public int? RestriccionId { get; set; }

        /// <summary>
        /// Identificador del protocolo evaluado; solo uno de los campos de origen
        /// tiene valor.
        /// </summary>
        public int? ProtocoloId { get; set; }

        /// <summary>
        /// Inicializa una nueva instancia del detalle de evaluacion.
        /// </summary>
        public EvaluacionRegla()
        {
        }
    }
}
