using System;
using System.Collections.Generic;
using NutriDiario.Dominio.Entidades;
using NutriDiario.Dominio.Enumeraciones;

namespace NutriDiario.Negocio.Evaluacion
{
    /// <summary>
    /// Calculo del cumplimiento porcentual usado en dias, semanas y reglas:
    /// (Cumple + 0,5 x Parcial) / total x 100, redondeado a entero.
    /// </summary>
    public static class CalculadoraCumplimiento
    {
        /// <summary>
        /// Calcula el porcentaje de cumplimiento a partir de los conteos.
        /// </summary>
        /// <param name="cumple">Cantidad de resultados Cumple.</param>
        /// <param name="parcial">Cantidad de resultados Parcial.</param>
        /// <param name="total">Total de resultados considerados.</param>
        /// <returns>Porcentaje entero entre 0 y 100 (0 si el total es cero).</returns>
        public static int Porcentaje(int cumple, int parcial, int total)
        {
            if (total <= 0)
            {
                return 0;
            }

            decimal valor = (cumple + 0.5m * parcial) / total * 100m;
            int redondeado = (int)Math.Round(valor, 0, MidpointRounding.AwayFromZero);

            if (redondeado < 0)
            {
                return 0;
            }

            if (redondeado > 100)
            {
                return 100;
            }

            return redondeado;
        }

        /// <summary>
        /// Calcula el porcentaje de cumplimiento de una lista de detalles.
        /// </summary>
        /// <param name="detalles">Detalles evaluados.</param>
        /// <returns>Porcentaje entero entre 0 y 100.</returns>
        public static int Porcentaje(IEnumerable<EvaluacionRegla> detalles)
        {
            if (detalles == null)
            {
                return 0;
            }

            int cumple = 0;
            int parcial = 0;
            int total = 0;

            foreach (EvaluacionRegla detalle in detalles)
            {
                if (detalle == null)
                {
                    continue;
                }

                total++;

                if (detalle.Resultado == ResultadoCumplimiento.Cumple)
                {
                    cumple++;
                }
                else if (detalle.Resultado == ResultadoCumplimiento.Parcial)
                {
                    parcial++;
                }
            }

            return Porcentaje(cumple, parcial, total);
        }
    }
}
