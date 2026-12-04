using System;
using System.Collections.Generic;

namespace NutriDiario.Negocio.Validacion
{
    /// <summary>
    /// Excepcion de validacion que agrupa todos los errores encontrados para
    /// mostrarlos juntos al usuario.
    /// </summary>
    public class ValidacionException : Exception
    {
        private readonly List<string> errores;

        /// <summary>
        /// Crea la excepcion con un unico error.
        /// </summary>
        /// <param name="error">Descripcion del error.</param>
        public ValidacionException(string error)
            : this(new List<string> { error })
        {
        }

        /// <summary>
        /// Crea la excepcion con la lista de errores encontrados.
        /// </summary>
        /// <param name="errores">Errores de validacion.</param>
        public ValidacionException(IList<string> errores)
            : base(ComponerMensaje(errores))
        {
            this.errores = errores == null ? new List<string>() : new List<string>(errores);
        }

        /// <summary>
        /// Lista de errores de validacion.
        /// </summary>
        public IList<string> Errores
        {
            get { return errores; }
        }

        /// <summary>
        /// Une los errores en un solo mensaje.
        /// </summary>
        private static string ComponerMensaje(IList<string> errores)
        {
            if (errores == null || errores.Count == 0)
            {
                return "Los datos no son válidos.";
            }

            return string.Join(" ", new List<string>(errores).ToArray());
        }
    }
}
