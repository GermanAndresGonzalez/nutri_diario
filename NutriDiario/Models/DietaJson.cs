using System.Collections.Generic;

namespace NutriDiario.Modelos
{
    /// <summary>
    /// Protocolo enviado por el JavaScript de la pagina Dieta.
    /// </summary>
    public class ProtocoloJson
    {
        /// <summary>
        /// Tipo de protocolo.
        /// </summary>
        public int tipo { get; set; }

        /// <summary>
        /// Nombre del protocolo.
        /// </summary>
        public string nombre { get; set; }

        /// <summary>
        /// Hora de inicio de la ventana (HH:mm).
        /// </summary>
        public string ventanaInicio { get; set; }

        /// <summary>
        /// Hora de fin de la ventana (HH:mm).
        /// </summary>
        public string ventanaFin { get; set; }

        /// <summary>
        /// Horarios del protocolo.
        /// </summary>
        public List<HorarioJson> horarios { get; set; }

        /// <summary>
        /// Inicializa una nueva instancia.
        /// </summary>
        public ProtocoloJson()
        {
            horarios = new List<HorarioJson>();
        }
    }

    /// <summary>
    /// Horario de comida enviado por el JavaScript de la pagina Dieta.
    /// </summary>
    public class HorarioJson
    {
        /// <summary>
        /// Tipo de comida.
        /// </summary>
        public int tipoComida { get; set; }

        /// <summary>
        /// Hora del dia (HH:mm).
        /// </summary>
        public string hora { get; set; }

        /// <summary>
        /// Tolerancia en minutos.
        /// </summary>
        public int tolerancia { get; set; }
    }

    /// <summary>
    /// Regla de composicion enviada por el JavaScript de la pagina Dieta.
    /// </summary>
    public class ReglaJson
    {
        /// <summary>
        /// Tipo de comida (0 = todas).
        /// </summary>
        public int tipoComida { get; set; }

        /// <summary>
        /// Grupo alimentario.
        /// </summary>
        public int grupo { get; set; }

        /// <summary>
        /// Porcentaje objetivo.
        /// </summary>
        public decimal porcentajeObjetivo { get; set; }

        /// <summary>
        /// Tolerancia porcentual.
        /// </summary>
        public decimal toleranciaPorcentual { get; set; }

        /// <summary>
        /// Modo de medicion.
        /// </summary>
        public int modo { get; set; }
    }

    /// <summary>
    /// Restriccion enviada por el JavaScript de la pagina Dieta.
    /// </summary>
    public class RestriccionJson
    {
        /// <summary>
        /// Tipo de restriccion.
        /// </summary>
        public int tipo { get; set; }

        /// <summary>
        /// Descripcion.
        /// </summary>
        public string descripcion { get; set; }

        /// <summary>
        /// Identificador del alimento del catalogo.
        /// </summary>
        public int? alimentoId { get; set; }

        /// <summary>
        /// Nombre del alimento escrito por el usuario.
        /// </summary>
        public string alimentoNombre { get; set; }

        /// <summary>
        /// Grupo del alimento elegido (solo para agrupar en pantalla; no es la
        /// restriccion por grupo).
        /// </summary>
        public int? alimentoGrupo { get; set; }

        /// <summary>
        /// Grupo alimentario (0 = ninguno).
        /// </summary>
        public int? grupo { get; set; }

        /// <summary>
        /// Preparacion (0 = ninguna).
        /// </summary>
        public int? preparacion { get; set; }

        /// <summary>
        /// Tipo de comida (0 = todas).
        /// </summary>
        public int? tipoComida { get; set; }

        /// <summary>
        /// Hora desde (HH:mm).
        /// </summary>
        public string horaDesde { get; set; }

        /// <summary>
        /// Hora hasta (HH:mm).
        /// </summary>
        public string horaHasta { get; set; }

        /// <summary>
        /// Maximo de consumos por semana.
        /// </summary>
        public int? maximoPorSemana { get; set; }
    }
}
