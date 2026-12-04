using System.Collections.Generic;
using NutriDiario.Dominio.Entidades;

namespace NutriDiario.Negocio.Validacion
{
    /// <summary>
    /// Validacion del comentario diario.
    /// </summary>
    public static class ValidadorComentarioDia
    {
        /// <summary>
        /// Valida el comentario del dia antes de guardarlo.
        /// </summary>
        /// <param name="comentario">Comentario a validar.</param>
        public static void Validar(ComentarioDia comentario)
        {
            List<string> errores = new List<string>();

            if (comentario == null)
            {
                errores.Add("El comentario es obligatorio.");
                throw new ValidacionException(errores);
            }

            if (string.IsNullOrWhiteSpace(comentario.Texto))
            {
                errores.Add("El texto del comentario es obligatorio.");
            }
            else if (comentario.Texto.Trim().Length > 1000)
            {
                errores.Add("El comentario no puede superar los 1000 caracteres.");
            }

            if (errores.Count > 0)
            {
                throw new ValidacionException(errores);
            }
        }
    }
}
