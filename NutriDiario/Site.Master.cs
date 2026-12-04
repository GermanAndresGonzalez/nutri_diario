using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NutriDiario
{
    /// <summary>
    /// Master Page de NutriDiario: header, menu, pie y contenedor de mensajes.
    /// </summary>
    public partial class SitioMaster : System.Web.UI.MasterPage
    {
        /// <summary>
        /// Agrega un alert de Bootstrap al contenedor de mensajes.
        /// </summary>
        /// <param name="texto">Texto o HTML del mensaje.</param>
        /// <param name="tipo">Tipo de alert: success, danger, warning o info.</param>
        /// <param name="esHtml">True si el texto ya es HTML confiable (solo desde codigo).</param>
        public void AgregarMensaje(string texto, string tipo, bool esHtml)
        {
            string clase = "alert-info";

            switch (tipo)
            {
                case "success":
                    clase = "alert-success";
                    break;
                case "danger":
                    clase = "alert-danger";
                    break;
                case "warning":
                    clase = "alert-warning";
                    break;
                default:
                    clase = "alert-info";
                    break;
            }

            StringBuilder html = new StringBuilder();
            html.Append("<div class=\"alert ").Append(clase).Append(" alert-dismissible fade show\" role=\"alert\">");
            html.Append(esHtml ? texto : System.Web.HttpUtility.HtmlEncode(texto));
            html.Append("<button type=\"button\" class=\"btn-close\" data-bs-dismiss=\"alert\" aria-label=\"Cerrar\"></button>");
            html.Append("</div>");

            phMensajes.Controls.Add(new LiteralControl(html.ToString()));
        }

        /// <summary>
        /// Devuelve "active" cuando la pagina solicitada es la indicada.
        /// </summary>
        /// <param name="rutaRelativa">Ruta con ~/ de la pagina.</param>
        /// <returns>Class de Bootstrap para el item del menu.</returns>
        protected string Activo(string rutaRelativa)
        {
            string actual = Request.AppRelativeCurrentExecutionFilePath;

            if (string.Equals(actual, rutaRelativa, StringComparison.OrdinalIgnoreCase))
            {
                return "active";
            }

            return string.Empty;
        }
    }
}
