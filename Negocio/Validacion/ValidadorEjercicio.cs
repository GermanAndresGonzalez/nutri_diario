using System.Collections.Generic;
using NutriDiario.Dominio.Entidades;

namespace NutriDiario.Negocio.Validacion
{
    /// <summary>
    /// Validacion de una actividad fisica registrada.
    /// </summary>
    public static class ValidadorEjercicio
    {
        /// <summary>
        /// Valida el ejercicio antes de guardarlo.
        /// </summary>
        /// <param name="ejercicio">Ejercicio a validar.</param>
        public static void Validar(Ejercicio ejercicio)
        {
            List<string> errores = new List<string>();

            if (ejercicio == null)
            {
                errores.Add("El ejercicio es obligatorio.");
                throw new ValidacionException(errores);
            }

            if (ejercicio.DuracionMinutos < 1 || ejercicio.DuracionMinutos > 600)
            {
                errores.Add("La duración del ejercicio debe estar entre 1 y 600 minutos.");
            }

            if (!string.IsNullOrWhiteSpace(ejercicio.Comentarios) && ejercicio.Comentarios.Trim().Length > 1000)
            {
                errores.Add("Los comentarios del ejercicio no pueden superar los 1000 caracteres.");
            }

            if (errores.Count > 0)
            {
                throw new ValidacionException(errores);
            }
        }
    }
}
