using System.Collections.Generic;
using NutriDiario.Dominio.Entidades;

namespace NutriDiario.Negocio.Validacion
{
    /// <summary>
    /// Validacion de un registro de peso corporal.
    /// </summary>
    public static class ValidadorRegistroPeso
    {
        /// <summary>
        /// Valida el registro de peso antes de guardarlo.
        /// </summary>
        /// <param name="registro">Registro a validar.</param>
        public static void Validar(RegistroPeso registro)
        {
            List<string> errores = new List<string>();

            if (registro == null)
            {
                errores.Add("El registro de peso es obligatorio.");
                throw new ValidacionException(errores);
            }

            if (registro.PesoKg < 20m || registro.PesoKg > 400m)
            {
                errores.Add("El peso debe estar entre 20 y 400 kg.");
            }

            if (!string.IsNullOrWhiteSpace(registro.Nota) && registro.Nota.Trim().Length > 1000)
            {
                errores.Add("La nota del peso no puede superar los 1000 caracteres.");
            }

            if (errores.Count > 0)
            {
                throw new ValidacionException(errores);
            }
        }
    }
}
