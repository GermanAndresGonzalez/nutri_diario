using System.Globalization;
using System.Text;

namespace NutriDiario.Negocio.Evaluacion
{
    /// <summary>
    /// Comparacion de textos para el usuario: ignora mayusculas, espacios
    /// sobrantes y tildes.
    /// </summary>
    public static class Textos
    {
        /// <summary>
        /// Indica si dos textos son equivalentes sin distinguir mayusculas ni tildes.
        /// </summary>
        /// <param name="primero">Primer texto.</param>
        /// <param name="segundo">Segundo texto.</param>
        /// <returns>True si representan el mismo nombre.</returns>
        public static bool SonIguales(string primero, string segundo)
        {
            string normalizadoPrimero = Normalizar(primero);
            string normalizadoSegundo = Normalizar(segundo);

            if (normalizadoPrimero.Length == 0 || normalizadoSegundo.Length == 0)
            {
                return false;
            }

            return string.Equals(normalizadoPrimero, normalizadoSegundo, System.StringComparison.Ordinal);
        }

        /// <summary>
        /// Normaliza un texto: quita tildes, recorta espacios y pasa a minusculas.
        /// </summary>
        /// <param name="texto">Texto a normalizar.</param>
        /// <returns>Texto normalizado (vacio si el original es nulo).</returns>
        public static string Normalizar(string texto)
        {
            if (texto == null)
            {
                return string.Empty;
            }

            string descompuesto = texto.Trim().Normalize(NormalizationForm.FormD);
            StringBuilder resultado = new StringBuilder(descompuesto.Length);

            foreach (char caracter in descompuesto)
            {
                UnicodeCategory categoria = CharUnicodeInfo.GetUnicodeCategory(caracter);

                if (categoria != UnicodeCategory.NonSpacingMark)
                {
                    resultado.Append(caracter);
                }
            }

            return resultado.ToString().Normalize(NormalizationForm.FormC).ToLowerInvariant();
        }
    }
}
