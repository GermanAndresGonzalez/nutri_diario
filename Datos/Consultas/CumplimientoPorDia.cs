using System;

using NutriDiario.Dominio.Enumeraciones;

namespace NutriDiario.Datos.Consultas
{
    /// <summary>
    /// Resultado de la consulta de cumplimiento: cantidad de comidas con un
    /// mismo resultado en un dia.
    /// </summary>
    public class CumplimientoPorDia
    {
        /// <summary>
        /// Fecha del dia contabilizado.
        /// </summary>
        public DateTime Fecha { get; set; }

        /// <summary>
        /// Resultado de cumplimiento contabilizado.
        /// </summary>
        public ResultadoCumplimiento Resultado { get; set; }

        /// <summary>
        /// Cantidad de comidas con ese resultado en la fecha.
        /// </summary>
        public int Cantidad { get; set; }

        /// <summary>
        /// Inicializa una nueva instancia del resultado.
        /// </summary>
        public CumplimientoPorDia()
        {
        }
    }
}