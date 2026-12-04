using NutriDiario.Dominio.Enumeraciones;

namespace NutriDiario.Infraestructura
{
    /// <summary>
    /// Semaforo de cumplimiento reutilizable: siempre muestra color, icono y texto.
    /// </summary>
    public static class Semaforo
    {
        /// <summary>
        /// Devuelve el HTML del semaforo para el resultado indicado.
        /// </summary>
        /// <param name="resultado">Resultado de cumplimiento.</param>
        /// <returns>HTML con el badge del semaforo.</returns>
        public static string Html(ResultadoCumplimiento resultado)
        {
            return "<span class=\"badge rounded-pill " + Clase(resultado) + "\"><i class=\"bi " + Icono(resultado) + " me-1\"></i>" + Texto(resultado) + "</span>";
        }

        /// <summary>
        /// Devuelve el texto del resultado.
        /// </summary>
        /// <param name="resultado">Resultado de cumplimiento.</param>
        /// <returns>Texto para el usuario.</returns>
        public static string Texto(ResultadoCumplimiento resultado)
        {
            switch (resultado)
            {
                case ResultadoCumplimiento.Cumple:
                    return "Cumple";
                case ResultadoCumplimiento.Parcial:
                    return "Parcial";
                default:
                    return "No cumple";
            }
        }

        /// <summary>
        /// Devuelve el icono de Bootstrap Icons del resultado.
        /// </summary>
        /// <param name="resultado">Resultado de cumplimiento.</param>
        /// <returns>Nombre de la clase del icono.</returns>
        public static string Icono(ResultadoCumplimiento resultado)
        {
            switch (resultado)
            {
                case ResultadoCumplimiento.Cumple:
                    return "bi-check-circle-fill";
                case ResultadoCumplimiento.Parcial:
                    return "bi-exclamation-circle-fill";
                default:
                    return "bi-x-circle-fill";
            }
        }

        /// <summary>
        /// Devuelve la clase CSS del badge segun el resultado.
        /// </summary>
        /// <param name="resultado">Resultado de cumplimiento.</param>
        /// <returns>Clase CSS del semaforo.</returns>
        public static string Clase(ResultadoCumplimiento resultado)
        {
            switch (resultado)
            {
                case ResultadoCumplimiento.Cumple:
                    return "badge-cumple";
                case ResultadoCumplimiento.Parcial:
                    return "badge-parcial";
                default:
                    return "badge-nocumple";
            }
        }
    }
}
