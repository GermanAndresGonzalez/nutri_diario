using System;
using System.Collections.Generic;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using NutriDiario.Dominio.Entidades;
using NutriDiario.Infraestructura;
using NutriDiario.Negocio.Evaluacion;

namespace NutriDiario
{
    /// <summary>
    /// Handler de sugerencias de alimentos para el autocompletado del diario.
    /// Devuelve JSON con id, nombre y grupo de cada coincidencia.
    /// </summary>
    public class Sugerencias : IHttpHandler
    {
        /// <summary>
        /// Si el handler es reutilizable entre requests.
        /// </summary>
        public bool IsReusable
        {
            get { return false; }
        }

        /// <summary>
        /// Procesa la busqueda ?q=texto y responde JSON.
        /// </summary>
        /// <param name="context">Contexto HTTP del request.</param>
        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "application/json";
            context.Response.ContentEncoding = Encoding.UTF8;
            context.Response.Cache.SetCacheability(HttpCacheability.NoCache);

            Guid usuarioId = UsuarioActual.Obtener(context);
            string texto = context.Request.QueryString["q"];

            List<object> datos = new List<object>();

            if (!string.IsNullOrWhiteSpace(texto))
            {
                foreach (Alimento alimento in Servicios.CrearDiario().BuscarAlimentos(usuarioId, texto.Trim()))
                {
                    datos.Add(new
                    {
                        id = alimento.Id,
                        nombre = alimento.Nombre,
                        grupo = (int)alimento.Grupo,
                        grupoTexto = Etiquetas.Grupo(alimento.Grupo)
                    });
                }
            }

            JavaScriptSerializer serializador = new JavaScriptSerializer();
            context.Response.Write(serializador.Serialize(datos));
        }
    }
}
