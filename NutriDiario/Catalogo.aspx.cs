using System;
using System.Collections.Generic;
using System.Web;
using NutriDiario.Dominio.Entidades;
using NutriDiario.Dominio.Enumeraciones;
using NutriDiario.Infraestructura;
using NutriDiario.Modelos;
using NutriDiario.Negocio.Evaluacion;

namespace NutriDiario
{
    /// <summary>
    /// Catalogo de alimentos del dispositivo con busqueda por nombre.
    /// </summary>
    public partial class PaginaCatalogo : PaginaBase
    {
        /// <summary>
        /// Muestra el catalogo o el resultado de la busqueda.
        /// </summary>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            Cargar(string.Empty);
        }

        /// <summary>
        /// Busca alimentos por nombre.
        /// </summary>
        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            Cargar(txtBuscar.Text.Trim());
        }

        /// <summary>
        /// Vuelve al listado completo.
        /// </summary>
        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtBuscar.Text = string.Empty;
            Cargar(string.Empty);
        }

        /// <summary>
        /// Carga el catalogo completo o filtrado.
        /// </summary>
        private void Cargar(string texto)
        {
            IList<Alimento> alimentos = string.IsNullOrEmpty(texto)
                ? Servicios.CrearDiario().ListarAlimentos(UsuarioId)
                : Servicios.CrearDiario().BuscarAlimentos(UsuarioId, texto);

            List<AlimentoVista> vistas = new List<AlimentoVista>();
            int sinClasificar = 0;

            foreach (Alimento alimento in alimentos)
            {
                AlimentoVista vista = new AlimentoVista();
                vista.Nombre = alimento.Nombre;
                vista.GrupoTexto = Etiquetas.Grupo(alimento.Grupo);
                vista.ClasificacionHtml = ClasificacionHtml(alimento.Clasificacion);
                vistas.Add(vista);

                if (alimento.Clasificacion == ClasificacionAlimento.SinClasificar)
                {
                    sinClasificar++;
                }
            }

            rptAlimentos.DataSource = vistas;
            rptAlimentos.DataBind();

            pnlSinResultados.Visible = vistas.Count == 0;

            litCantidad.Text = vistas.Count == 1
                ? "1 alimento"
                : vistas.Count + " alimentos";

            if (sinClasificar > 0)
            {
                litCantidad.Text = litCantidad.Text + " · " + sinClasificar + " sin clasificar";
            }
        }

        /// <summary>
        /// Devuelve el HTML del chip de clasificacion.
        /// </summary>
        private static string ClasificacionHtml(ClasificacionAlimento clasificacion)
        {
            switch (clasificacion)
            {
                case ClasificacionAlimento.Recomendado:
                    return "<span class=\"badge rounded-pill badge-cumple\"><i class=\"bi bi-check-circle-fill me-1\"></i>Recomendado</span>";
                case ClasificacionAlimento.Neutro:
                    return "<span class=\"badge rounded-pill badge-parcial\"><i class=\"bi bi-dash-circle-fill me-1\"></i>Neutro</span>";
                case ClasificacionAlimento.NoDeseable:
                    return "<span class=\"badge rounded-pill badge-nocumple\"><i class=\"bi bi-x-circle-fill me-1\"></i>No deseable</span>";
                default:
                    return "<span class=\"chip chip-soft\">Sin clasificar</span>";
            }
        }
    }
}
