using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using NutriDiario.Dominio.Entidades;
using NutriDiario.Dominio.Enumeraciones;
using NutriDiario.Infraestructura;
using NutriDiario.Modelos;
using NutriDiario.Negocio;
using NutriDiario.Negocio.Evaluacion;
using NutriDiario.Negocio.Resultados;
using NutriDiario.Negocio.Validacion;

namespace NutriDiario
{
    /// <summary>
    /// Pantalla Hoy: resumen del dia con dieta, ayuno, reglas, comidas,
    /// comentario y ejercicios.
    /// </summary>
    public partial class PaginaHoy : PaginaBase
    {
        private DateTime fechaVista;

        /// <summary>
        /// Carga la pagina con la fecha pedida por query string.
        /// </summary>
        protected void Page_Load(object sender, EventArgs e)
        {
            fechaVista = LeerFecha();

            if (!IsPostBack)
            {
                Cargar();
            }
        }

        /// <summary>
        /// Lee ?fecha=yyyy-MM-dd y nunca devuelve una fecha futura.
        /// </summary>
        private DateTime LeerFecha()
        {
            string valor = Request.QueryString["fecha"];
            DateTime fecha;

            if (!string.IsNullOrEmpty(valor) &&
                DateTime.TryParseExact(valor, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out fecha))
            {
                return fecha.Date > Reloj.Hoy ? Reloj.Hoy : fecha.Date;
            }

            return Reloj.Hoy;
        }

        /// <summary>
        /// Arma el resumen del dia y lo muestra.
        /// </summary>
        private void Cargar()
        {
            ResumenDia resumen = Servicios.CrearDiario().ObtenerDia(UsuarioId, fechaVista);

            litFecha.Text = HttpUtility.HtmlEncode(Numeros.Fecha(fechaVista));
            lnkDiaAnterior.NavigateUrl = "Default.aspx?fecha=" + Numeros.FechaIso(fechaVista.AddDays(-1));
            lnkDiaSiguiente.NavigateUrl = "Default.aspx?fecha=" + Numeros.FechaIso(fechaVista.AddDays(1));
            lnkDiaSiguiente.Visible = fechaVista < Reloj.Hoy;

            pnlSinDieta.Visible = resumen.Dieta == null;
            pnlPlan.Visible = resumen.Dieta != null;

            litCantidadComidas.Text = resumen.Comidas.Count == 1
                ? "1 comida"
                : resumen.Comidas.Count + " comidas";

            rptComidas.DataSource = ConstruirComidas(resumen.Comidas);
            rptComidas.DataBind();

            pnlSinComidas.Visible = resumen.Comidas.Count == 0;

            txtComentario.Text = resumen.Comentario == null ? string.Empty : resumen.Comentario.Texto;

            pnlEjercicios.Visible = resumen.Ejercicios.Count > 0;

            if (resumen.Ejercicios.Count > 0)
            {
                rptEjercicios.DataSource = ConstruirEjercicios(resumen.Ejercicios);
                rptEjercicios.DataBind();
            }

            if (resumen.Dieta == null)
            {
                return;
            }

            litNombreDieta.Text = HttpUtility.HtmlEncode(resumen.Dieta.Nombre);
            litNutricionista.Text = string.IsNullOrWhiteSpace(resumen.Dieta.Nutricionista)
                ? string.Empty
                : HttpUtility.HtmlEncode("Nutricionista: " + resumen.Dieta.Nutricionista);

            litProtocolo.Text = HttpUtility.HtmlEncode(DescripcionProtocolo(resumen.Dieta));

            MostrarAyuno(resumen);

            litReglas.Text = ConstruirReglas(resumen.Reglas);
        }

        /// <summary>
        /// Muestra la tarjeta de ayuno con su semaforo.
        /// </summary>
        private void MostrarAyuno(ResumenDia resumen)
        {
            EvaluacionAyuno ayuno = resumen.Ayuno;

            pnlAyuno.Visible = ayuno != null;

            if (ayuno == null)
            {
                return;
            }

            litSemaforoAyuno.Text = Semaforo.Html(ayuno.Resultado);

            litVentanaAyuno.Text = resumen.VentanaInicio.HasValue && resumen.VentanaFin.HasValue
                ? Numeros.Hora(resumen.VentanaInicio.Value) + " a " + Numeros.Hora(resumen.VentanaFin.Value)
                : "Sin ventana";

            litHorasAyuno.Text = Etiquetas.Horas(ayuno.HorasAyunoReales) + " h / " + Etiquetas.Horas(ayuno.HorasAyunoObjetivo) + " h";
            litMensajeAyuno.Text = HttpUtility.HtmlEncode(ayuno.Mensaje);
        }

        /// <summary>
        /// Construye las comidas con sus items y detalles para el repeater.
        /// </summary>
        private static List<ComidaVista> ConstruirComidas(IList<RegistroComida> comidas)
        {
            List<ComidaVista> vistas = new List<ComidaVista>();

            foreach (RegistroComida registro in comidas)
            {
                ComidaVista vista = new ComidaVista();
                vista.Id = registro.Id;
                vista.HoraTexto = Etiquetas.Hora(registro.Inicio.TimeOfDay);
                vista.TipoTexto = Etiquetas.NombreTipoComida(registro.TipoComida);
                vista.PorcionesTexto = Numeros.Decimal(registro.Porciones) + (registro.Porciones == 1m ? " porción" : " porciones");
                vista.Comentarios = registro.Comentarios;

                if (registro.Fin.HasValue)
                {
                    vista.HoraTexto = vista.HoraTexto + " – " + Etiquetas.Hora(registro.Fin.Value.TimeOfDay);
                }

                if (registro.Evaluacion != null && !registro.DietaId.HasValue)
                {
                    vista.Semaforo = "<span class=\"chip chip-soft\">Sin dieta</span>";
                }
                else if (registro.Evaluacion != null)
                {
                    vista.Semaforo = Semaforo.Html(registro.Evaluacion.ResultadoGeneral);

                    foreach (EvaluacionRegla detalle in registro.Evaluacion.Detalles)
                    {
                        DetalleVista detalleVista = new DetalleVista();
                        detalleVista.Descripcion = detalle.Descripcion;
                        detalleVista.Semaforo = Semaforo.Html(detalle.Resultado);
                        detalleVista.ValorEsperado = detalle.ValorEsperado;
                        detalleVista.ValorObtenido = detalle.ValorObtenido;
                        detalleVista.Mensaje = detalle.Mensaje;
                        vista.Detalles.Add(detalleVista);
                    }
                }

                foreach (ItemIngerido item in registro.Items)
                {
                    ItemVista itemVista = new ItemVista();
                    itemVista.Texto = TextoItem(item);
                    vista.Items.Add(itemVista);
                }

                vistas.Add(vista);
            }

            return vistas;
        }

        /// <summary>
        /// Arma el texto de un item: nombre, preparacion y cantidad.
        /// </summary>
        private static string TextoItem(ItemIngerido item)
        {
            string cantidad = item.Unidad == UnidadCantidad.PorcentajePlato
                ? Numeros.Decimal(item.Cantidad) + " % del plato"
                : Numeros.Decimal(item.Cantidad) + " g";

            return item.Nombre + " (" + Listas.PreparacionTexto(item.Preparacion).ToLowerInvariant() + ", " + cantidad + ")";
        }

        /// <summary>
        /// Construye la lista de ejercicios para mostrar.
        /// </summary>
        private static List<EjercicioVista> ConstruirEjercicios(IList<Ejercicio> ejercicios)
        {
            List<EjercicioVista> vistas = new List<EjercicioVista>();

            foreach (Ejercicio ejercicio in ejercicios)
            {
                EjercicioVista vista = new EjercicioVista();
                vista.TipoTexto = NombreTipoEjercicio(ejercicio.Tipo);
                vista.DuracionTexto = ejercicio.DuracionMinutos + " min";
                vistas.Add(vista);
            }

            return vistas;
        }

        /// <summary>
        /// Devuelve el nombre visible del tipo de ejercicio.
        /// </summary>
        private static string NombreTipoEjercicio(TipoEjercicio tipo)
        {
            switch (tipo)
            {
                case TipoEjercicio.Caminata:
                    return "Caminata";
                case TipoEjercicio.Gimnasio:
                    return "Gimnasio";
                case TipoEjercicio.Bicicleta:
                    return "Bicicleta";
                case TipoEjercicio.Natacion:
                    return "Natación";
                default:
                    return "Otro";
            }
        }

        /// <summary>
        /// Describe el protocolo de la dieta para la tarjeta del plan.
        /// </summary>
        private static string DescripcionProtocolo(Dieta dieta)
        {
            if (dieta.Protocolos == null || dieta.Protocolos.Count == 0)
            {
                return "Sin protocolo de comidas.";
            }

            Protocolo protocolo = dieta.Protocolos[0];

            if (protocolo.Tipo == TipoProtocolo.AyunoIntermitente && protocolo.VentanaInicio.HasValue && protocolo.VentanaFin.HasValue)
            {
                return "Ayuno intermitente · ventana " + Etiquetas.Hora(protocolo.VentanaInicio.Value) +
                    " a " + Etiquetas.Hora(protocolo.VentanaFin.Value);
            }

            if (protocolo.Tipo == TipoProtocolo.HorariosFijos)
            {
                StringBuilder texto = new StringBuilder("Horarios fijos: ");

                for (int i = 0; i < protocolo.Horarios.Count; i++)
                {
                    if (i > 0)
                    {
                        texto.Append(" · ");
                    }

                    texto.Append(Etiquetas.NombreTipoComida(protocolo.Horarios[i].TipoComida));
                    texto.Append(" ");
                    texto.Append(Etiquetas.Hora(protocolo.Horarios[i].Hora));
                }

                return texto.ToString();
            }

            return "Esquema libre, sin horarios fijos.";
        }

        /// <summary>
        /// Construye el HTML de las reglas agrupadas por tipo de comida.
        /// </summary>
        private static string ConstruirReglas(IList<ReglasTipoComida> grupos)
        {
            if (grupos == null || grupos.Count == 0)
            {
                return "<div class=\"card p-3 texto-suave small\">No hay reglas de composición cargadas.</div>";
            }

            StringBuilder html = new StringBuilder();

            foreach (ReglasTipoComida grupo in grupos)
            {
                string titulo = grupo.TipoComida.HasValue
                    ? Etiquetas.NombreTipoComida(grupo.TipoComida.Value)
                    : "Todas las comidas";

                html.Append("<div class=\"card p-3 mb-2\">");
                html.Append("<div class=\"etiqueta-seccion mb-2\">").Append(HttpUtility.HtmlEncode(titulo)).Append("</div>");

                foreach (ReglaComposicion regla in grupo.Reglas)
                {
                    string modo = regla.Modo == ModoMedicion.Visual ? "Visual" : "Cantidad";
                    string detalle = Etiquetas.Porcentaje(regla.PorcentajeObjetivo) + " % ± " + Etiquetas.Porcentaje(regla.ToleranciaPorcentual) + " · " + modo;

                    html.Append("<div class=\"d-flex justify-content-between small py-1 border-bottom\">");
                    html.Append("<span><i class=\"bi bi-circle-fill me-2\" style=\"font-size:.45rem;color:var(--nd-primary);vertical-align:middle\"></i>")
                        .Append(HttpUtility.HtmlEncode(Etiquetas.Grupo(regla.Grupo))).Append("</span>");
                    html.Append("<span class=\"mono texto-suave\">").Append(HttpUtility.HtmlEncode(detalle)).Append("</span>");
                    html.Append("</div>");
                }

                html.Append("</div>");
            }

            return html.ToString();
        }

        /// <summary>
        /// Guarda el comentario del dia.
        /// </summary>
        protected void btnGuardarComentario_Click(object sender, EventArgs e)
        {
            try
            {
                ComentarioDia comentario = new ComentarioDia();
                comentario.UsuarioId = UsuarioId;
                comentario.Fecha = fechaVista;
                comentario.Texto = txtComentario.Text;

                Servicios.CrearSeguimiento().GuardarComentario(comentario, UsuarioId);
                MostrarMensaje("Comentario guardado.", "success");
                Cargar();
            }
            catch (ValidacionException ex)
            {
                MostrarErrores(ex);
            }
        }

        /// <summary>
        /// Elimina una comida del dia.
        /// </summary>
        protected void rptComidas_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "Eliminar")
            {
                return;
            }

            int id;
            int.TryParse(Convert.ToString(e.CommandArgument, CultureInfo.InvariantCulture), out id);

            if (id > 0)
            {
                Servicios.CrearDiario().EliminarComida(id, UsuarioId);
                MostrarMensaje("Comida eliminada.", "success");
            }

            Cargar();
        }

        /// <summary>
        /// Enlaza los items y el detalle de cada comida.
        /// </summary>
        protected void rptComidas_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            ComidaVista vista = e.Item.DataItem as ComidaVista;

            if (vista == null)
            {
                return;
            }

            Repeater rptItems = e.Item.FindControl("rptItems") as Repeater;

            if (rptItems != null)
            {
                rptItems.DataSource = vista.Items;
                rptItems.DataBind();
            }

            Repeater rptDetalles = e.Item.FindControl("rptDetalles") as Repeater;

            if (rptDetalles != null)
            {
                rptDetalles.DataSource = vista.Detalles;
                rptDetalles.DataBind();
            }

            Literal litSinDetalle = e.Item.FindControl("litSinDetalle") as Literal;

            if (litSinDetalle != null && vista.Detalles.Count == 0)
            {
                litSinDetalle.Text = "<p class=\"small texto-suave mb-0\">Esta comida no tiene evaluación.</p>";
            }
        }
    }
}
