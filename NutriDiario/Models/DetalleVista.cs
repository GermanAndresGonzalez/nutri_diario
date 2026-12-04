namespace NutriDiario.Modelos
{
    /// <summary>
    /// Detalle de evaluacion listo para mostrar.
    /// </summary>
    public class DetalleVista
    {
        /// <summary>
        /// Descripcion de la regla evaluada.
        /// </summary>
        public string Descripcion { get; set; }

        /// <summary>
        /// HTML del semaforo.
        /// </summary>
        public string Semaforo { get; set; }

        /// <summary>
        /// Valor esperado.
        /// </summary>
        public string ValorEsperado { get; set; }

        /// <summary>
        /// Valor obtenido.
        /// </summary>
        public string ValorObtenido { get; set; }

        /// <summary>
        /// Mensaje explicativo.
        /// </summary>
        public string Mensaje { get; set; }
    }
}
