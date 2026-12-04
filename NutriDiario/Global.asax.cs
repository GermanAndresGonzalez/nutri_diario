using System;
using System.Diagnostics;
using System.Web;

namespace NutriDiario
{
    /// <summary>
    /// Eventos globales de la aplicacion.
    /// </summary>
    public class Global : System.Web.HttpApplication
    {
        /// <summary>
        /// Inicio de la aplicacion.
        /// </summary>
        protected void Application_Start(object sender, EventArgs e)
        {
        }

        /// <summary>
        /// Registra las excepciones no controladas para poder diagnosticarlas.
        /// </summary>
        protected void Application_Error(object sender, EventArgs e)
        {
            Exception excepcion = Server.GetLastError();

            if (excepcion != null)
            {
                Trace.TraceError("Error no controlado en NutriDiario: " + excepcion);
            }
        }
    }
}
