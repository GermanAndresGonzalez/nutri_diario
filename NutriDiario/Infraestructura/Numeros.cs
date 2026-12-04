using System;
using System.Globalization;
using System.Web.UI.WebControls;
using NutriDiario.Negocio.Evaluacion;

namespace NutriDiario.Infraestructura
{
    /// <summary>
    /// Conversion y formato de numeros y fechas: los input type="number" envian
    /// punto decimal (cultura invariante) y la UI muestra con cultura es-AR.
    /// </summary>
    public static class Numeros
    {
        private static readonly CultureInfo Argentina = CultureInfo.GetCultureInfo("es-AR");

        /// <summary>
        /// Intenta leer un decimal escrito con punto decimal.
        /// </summary>
        /// <param name="texto">Texto del control.</param>
        /// <param name="valor">Valor convertido.</param>
        /// <returns>True si se pudo convertir.</returns>
        public static bool TryDecimal(string texto, out decimal valor)
        {
            return decimal.TryParse((texto == null ? string.Empty : texto.Trim()), NumberStyles.Number, CultureInfo.InvariantCulture, out valor);
        }

        /// <summary>
        /// Intenta leer un entero escrito en cultura invariante.
        /// </summary>
        /// <param name="texto">Texto del control.</param>
        /// <param name="valor">Valor convertido.</param>
        /// <returns>True si se pudo convertir.</returns>
        public static bool TryEntero(string texto, out int valor)
        {
            return int.TryParse((texto == null ? string.Empty : texto.Trim()), NumberStyles.Integer, CultureInfo.InvariantCulture, out valor);
        }

        /// <summary>
        /// Intenta leer una hora en formato HH:mm.
        /// </summary>
        /// <param name="texto">Texto del control.</param>
        /// <param name="valor">Hora convertida.</param>
        /// <returns>True si se pudo convertir.</returns>
        public static bool TryHora(string texto, out TimeSpan valor)
        {
            return TimeSpan.TryParse((texto == null ? string.Empty : texto.Trim()), CultureInfo.InvariantCulture, out valor);
        }

        /// <summary>
        /// Formatea un decimal con la cultura es-AR.
        /// </summary>
        /// <param name="valor">Valor a mostrar.</param>
        /// <returns>Texto con coma decimal.</returns>
        public static string Decimal(decimal valor)
        {
            return valor.ToString("0.##", Argentina);
        }

        /// <summary>
        /// Formatea una fecha larga: "Martes 2 de diciembre".
        /// </summary>
        /// <param name="fecha">Fecha a mostrar.</param>
        /// <returns>Fecha en texto.</returns>
        public static string Fecha(DateTime fecha)
        {
            string texto = fecha.ToString("dddd d 'de' MMMM", Argentina);

            if (texto.Length > 0)
            {
                return char.ToUpper(texto[0], Argentina) + texto.Substring(1);
            }

            return texto;
        }

        /// <summary>
        /// Formatea una fecha corta: "02/12/2026".
        /// </summary>
        /// <param name="fecha">Fecha a mostrar.</param>
        /// <returns>Fecha en texto.</returns>
        public static string FechaCorta(DateTime fecha)
        {
            return fecha.ToString("dd/MM/yyyy", Argentina);
        }

        /// <summary>
        /// Formatea una fecha para un input type="date" (yyyy-MM-dd).
        /// </summary>
        /// <param name="fecha">Fecha a mostrar.</param>
        /// <returns>Fecha en formato ISO.</returns>
        public static string FechaIso(DateTime fecha)
        {
            return fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Formatea una hora para un input type="time" (HH:mm).
        /// </summary>
        /// <param name="hora">Hora a mostrar.</param>
        /// <returns>Hora en formato HH:mm.</returns>
        public static string HoraIso(TimeSpan hora)
        {
            return hora.ToString(@"hh\:mm", CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Formatea una hora del dia para mostrar.
        /// </summary>
        /// <param name="hora">Hora a mostrar.</param>
        /// <returns>Hora en formato HH:mm.</returns>
        public static string Hora(TimeSpan hora)
        {
            return Etiquetas.Hora(hora);
        }

        /// <summary>
        /// Carga una lista de opciones en un DropDownList conservando el valor
        /// seleccionado si todavia existe.
        /// </summary>
        /// <param name="lista">Control a llenar.</param>
        /// <param name="opciones">Opciones a cargar.</param>
        public static void Cargar(DropDownList lista, System.Collections.Generic.IList<Opcion> opciones)
        {
            lista.Items.Clear();

            foreach (Opcion opcion in opciones)
            {
                lista.Items.Add(new ListItem(opcion.Texto, opcion.Valor.ToString(CultureInfo.InvariantCulture)));
            }
        }
    }
}
