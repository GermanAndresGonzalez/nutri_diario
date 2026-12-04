using System;
using System.Text;
using System.Web;
using System.Web.UI;
using NutriDiario.Negocio.Validacion;

namespace NutriDiario.Infraestructura
{
    /// <summary>
    /// Pagina base de la aplicacion: expone el dispositivo actual y helpers para
    /// mostrar mensajes en el PlaceHolder de la Master Page.
    /// </summary>
    public class PaginaBase : Page
    {
        /// <summary>
        /// Identificador anonimo del dispositivo actual.
        /// </summary>
        protected Guid UsuarioId
        {
            get { return UsuarioActual.Obtener(Context); }
        }

        /// <summary>
        /// Muestra un alert de Bootstrap en la Master Page.
        /// </summary>
        /// <param name="texto">Texto del mensaje (se codifica si no es HTML).</param>
        /// <param name="tipo">Tipo de alert: success, danger, warning o info.</param>
        protected void MostrarMensaje(string texto, string tipo)
        {
            MostrarMensajeHtml(texto, tipo, false);
        }

        /// <summary>
        /// Muestra los errores de validacion en un solo alert.
        /// </summary>
        /// <param name="excepcion">Excepcion de validacion.</param>
        protected void MostrarErrores(ValidacionException excepcion)
        {
            if (excepcion == null || excepcion.Errores == null || excepcion.Errores.Count == 0)
            {
                MostrarMensaje("No se pudieron guardar los datos.", "danger");
                return;
            }

            StringBuilder html = new StringBuilder();
            html.Append("<ul class=\"mb-0 ps-3\">");

            foreach (string error in excepcion.Errores)
            {
                html.Append("<li>").Append(HttpUtility.HtmlEncode(error)).Append("</li>");
            }

            html.Append("</ul>");

            MostrarMensajeHtml(html.ToString(), "danger", true);
        }

        /// <summary>
        /// Envia el mensaje a la Master Page para que lo pinte.
        /// </summary>
        private void MostrarMensajeHtml(string texto, string tipo, bool esHtml)
        {
            SitioMaster master = Master as SitioMaster;

            if (master != null)
            {
                master.AgregarMensaje(texto, tipo, esHtml);
            }
        }
    }
}
