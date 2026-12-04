using System;

namespace NutriDiario.Negocio
{
    /// <summary>
    /// Fecha y hora actuales en la zona horaria de Argentina, independientemente
    /// de la zona horaria del servidor donde se publique la aplicacion.
    /// Usar Reloj.Ahora y Reloj.Hoy en lugar de DateTime.Now y DateTime.Today.
    /// </summary>
    public static class Reloj
    {
        private static readonly TimeZoneInfo ZonaArgentina = ObtenerZona();

        /// <summary>
        /// Fecha y hora actuales de Argentina.
        /// </summary>
        public static DateTime Ahora
        {
            get { return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, ZonaArgentina); }
        }

        /// <summary>
        /// Fecha actual de Argentina (sin hora).
        /// </summary>
        public static DateTime Hoy
        {
            get { return Ahora.Date; }
        }

        private static TimeZoneInfo ObtenerZona()
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById("Argentina Standard Time");
            }
            catch (TimeZoneNotFoundException)
            {
                // Argentina usa UTC-3 sin horario de verano.
                return TimeZoneInfo.CreateCustomTimeZone("Argentina", TimeSpan.FromHours(-3), "Argentina", "Argentina");
            }
        }
    }
}
