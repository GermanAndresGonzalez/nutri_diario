using System;
using System.Web;
using NutriDiario.Negocio;

namespace NutriDiario.Infraestructura
{
    /// <summary>
    /// Identifica al dispositivo actual con un Guid guardado en la cookie
    /// "NutriDiarioId". No hay login: la cookie es la identidad.
    /// </summary>
    public static class UsuarioActual
    {
        /// <summary>
        /// Nombre de la cookie que guarda el identificador del dispositivo.
        /// </summary>
        public const string NombreCookie = "NutriDiarioId";

        private const string ClaveItems = "NutriDiario.UsuarioId";

        /// <summary>
        /// Obtiene el identificador del dispositivo desde la cookie. Si no existe
        /// o no es un Guid valido, genera uno nuevo y lo guarda.
        /// </summary>
        /// <param name="contexto">Contexto HTTP del request actual.</param>
        /// <returns>Identificador anonimo del dispositivo.</returns>
        public static Guid Obtener(HttpContext contexto)
        {
            if (contexto == null)
            {
                throw new ArgumentNullException("contexto");
            }

            object guardado = contexto.Items[ClaveItems];

            if (guardado is Guid)
            {
                return (Guid)guardado;
            }

            Guid usuarioId = LeerCookie(contexto);

            if (usuarioId == Guid.Empty)
            {
                usuarioId = Guid.NewGuid();
                GuardarCookie(contexto, usuarioId);
            }

            contexto.Items[ClaveItems] = usuarioId;
            return usuarioId;
        }

        /// <summary>
        /// Lee la cookie y devuelve el Guid guardado, o Guid.Empty si no es valida.
        /// </summary>
        private static Guid LeerCookie(HttpContext contexto)
        {
            HttpCookie cookie = contexto.Request.Cookies[NombreCookie];

            if (cookie == null || string.IsNullOrEmpty(cookie.Value))
            {
                return Guid.Empty;
            }

            Guid usuarioId;

            if (Guid.TryParse(cookie.Value, out usuarioId))
            {
                return usuarioId;
            }

            return Guid.Empty;
        }

        /// <summary>
        /// Guarda la cookie con el identificador del dispositivo.
        /// </summary>
        private static void GuardarCookie(HttpContext contexto, Guid usuarioId)
        {
            HttpCookie cookie = new HttpCookie(NombreCookie, usuarioId.ToString());

            cookie.HttpOnly = true;
            cookie.Secure = contexto.Request.IsSecureConnection;
            cookie.Expires = Reloj.Ahora.AddYears(2);

            try
            {
                cookie.SameSite = SameSiteMode.Lax;
            }
            catch (ArgumentException)
            {
                // Versiones de .NET sin soporte de SameSite: la cookie igual funciona.
            }

            contexto.Response.Cookies.Add(cookie);
        }
    }
}
