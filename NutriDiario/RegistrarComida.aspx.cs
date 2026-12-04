using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using NutriDiario.Dominio.Entidades;
using NutriDiario.Dominio.Enumeraciones;
using NutriDiario.Infraestructura;
using NutriDiario.Modelos;
using NutriDiario.Negocio;
using NutriDiario.Negocio.Evaluacion;
using NutriDiario.Negocio.Validacion;

namespace NutriDiario
{
    /// <summary>
    /// Pantalla para registrar una comida del diario con sus items.
    /// </summary>
    public partial class PaginaRegistrarComida : PaginaBase
    {
        /// <summary>
        /// Prepara el formulario en la primera carga.
        /// </summary>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Inicializar();
            }
        }

        /// <summary>
        /// Deja el formulario con los valores por defecto.
        /// </summary>
        private void Inicializar()
        {
            Numeros.Cargar(ddlTipoComida, Listas.TiposComida());
            ddlTipoComida.SelectedValue = ((int)TipoComida.Almuerzo).ToString(CultureInfo.InvariantCulture);

            txtFecha.Text = Numeros.FechaIso(Reloj.Hoy);
            txtHoraInicio.Text = Numeros.HoraIso(TimeSpan.FromHours(Reloj.Ahora.Hour).Add(TimeSpan.FromMinutes(Reloj.Ahora.Minute)));
            txtHoraFin.Text = string.Empty;
            txtPorciones.Text = "1";
            txtComentarios.Text = string.Empty;
            hfItems.Value = "[]";

            pnlFormulario.Visible = true;
            pnlResultado.Visible = false;

            litDatosJs.Text = SerializarDatos();
        }

        /// <summary>
        /// Serializa las opciones de los desplegables para el JavaScript de la pagina.
        /// </summary>
        private static string SerializarDatos()
        {
            JavaScriptSerializer serializador = new JavaScriptSerializer();

            List<object> grupos = new List<object>();

            foreach (Opcion opcion in Listas.Grupos())
            {
                grupos.Add(new { valor = opcion.Valor, texto = opcion.Texto });
            }

            List<object> preparaciones = new List<object>();

            foreach (Opcion opcion in Listas.Preparaciones())
            {
                preparaciones.Add(new { valor = opcion.Valor, texto = opcion.Texto });
            }

            List<object> unidades = new List<object>();

            foreach (Opcion opcion in Listas.Unidades())
            {
                unidades.Add(new { valor = opcion.Valor, texto = opcion.Texto });
            }

            return serializador.Serialize(new { grupos = grupos, preparaciones = preparaciones, unidades = unidades });
        }

        /// <summary>
        /// Arma la comida, la guarda y muestra el resultado de la evaluacion.
        /// </summary>
        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            DateTime fecha;
            TimeSpan horaInicio;
            TimeSpan horaFin = TimeSpan.Zero;
            bool tieneFin;
            decimal porciones;

            if (!DateTime.TryParseExact(txtFecha.Text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out fecha))
            {
                MostrarMensaje("La fecha de la comida no es válida.", "danger");
                return;
            }

            if (!Numeros.TryHora(txtHoraInicio.Text, out horaInicio))
            {
                MostrarMensaje("La hora de inicio no es válida.", "danger");
                return;
            }

            tieneFin = !string.IsNullOrWhiteSpace(txtHoraFin.Text);

            if (tieneFin && !Numeros.TryHora(txtHoraFin.Text, out horaFin))
            {
                MostrarMensaje("La hora de término no es válida.", "danger");
                return;
            }

            if (!Numeros.TryDecimal(txtPorciones.Text, out porciones))
            {
                MostrarMensaje("La cantidad de porciones no es válida.", "danger");
                return;
            }

            List<ItemComidaJson> itemsJson;

            try
            {
                JavaScriptSerializer serializador = new JavaScriptSerializer();
                itemsJson = serializador.Deserialize<List<ItemComidaJson>>(string.IsNullOrEmpty(hfItems.Value) ? "[]" : hfItems.Value);
            }
            catch (ArgumentException)
            {
                MostrarMensaje("No se pudieron leer los alimentos cargados. Volvé a intentarlo.", "danger");
                return;
            }

            if (itemsJson == null || itemsJson.Count == 0)
            {
                MostrarMensaje("Agregá al menos un alimento.", "danger");
                return;
            }

            RegistroComida registro = new RegistroComida();
            registro.UsuarioId = UsuarioId;
            registro.TipoComida = (TipoComida)int.Parse(ddlTipoComida.SelectedValue, CultureInfo.InvariantCulture);
            registro.Inicio = fecha.Date.Add(horaInicio);
            registro.Fin = tieneFin ? (DateTime?)fecha.Date.Add(horaFin) : null;

            // Si la hora de fin es menor que la de inicio, la comida termino al dia siguiente (por ejemplo 23:30 a 00:15).
            if (registro.Fin.HasValue && registro.Fin.Value < registro.Inicio)
            {
                registro.Fin = registro.Fin.Value.AddDays(1);
            }
            registro.Porciones = porciones;
            registro.Comentarios = txtComentarios.Text.Trim();

            foreach (ItemComidaJson itemJson in itemsJson)
            {
                if (!Enum.IsDefined(typeof(GrupoAlimentario), itemJson.grupo) ||
                    !Enum.IsDefined(typeof(Preparacion), itemJson.preparacion) ||
                    !Enum.IsDefined(typeof(UnidadCantidad), itemJson.unidad))
                {
                    MostrarMensaje("Revisá el grupo, la preparación y la unidad de los alimentos.", "danger");
                    return;
                }

                ItemIngerido item = new ItemIngerido();
                item.Nombre = (itemJson.nombre == null ? string.Empty : itemJson.nombre.Trim());
                item.Grupo = (GrupoAlimentario)itemJson.grupo;
                item.Preparacion = (Preparacion)itemJson.preparacion;
                item.Cantidad = itemJson.cantidad;
                item.Unidad = (UnidadCantidad)itemJson.unidad;
                item.AlimentoId = itemJson.alimentoId;

                registro.Items.Add(item);
            }

            try
            {
                RegistroComida guardado = Servicios.CrearDiario().RegistrarComida(registro, UsuarioId);
                MostrarResultado(guardado);
            }
            catch (ValidacionException ex)
            {
                MostrarErrores(ex);
            }
        }

        /// <summary>
        /// Muestra el resultado de la evaluacion de la comida guardada.
        /// </summary>
        private void MostrarResultado(RegistroComida registro)
        {
            pnlFormulario.Visible = false;
            pnlResultado.Visible = true;

            string fecha = Numeros.Fecha(registro.Inicio);
            litComidaEvaluada.Text = HttpUtility.HtmlEncode(Etiquetas.NombreTipoComida(registro.TipoComida) + " · " + fecha + " · " + Etiquetas.Hora(registro.Inicio.TimeOfDay));

            if (registro.Evaluacion == null)
            {
                litSemaforoGeneral.Text = string.Empty;
                litMensajeGeneral.Text = string.Empty;
                rptResultados.DataSource = new List<DetalleVista>();
                rptResultados.DataBind();
                return;
            }

            if (!registro.DietaId.HasValue)
            {
                litSemaforoGeneral.Text = "<span class=\"chip chip-soft\">Sin dieta vigente</span>";
                litMensajeGeneral.Text = "La comida se guardó, pero no había una dieta vigente para esa fecha.";
                rptResultados.DataSource = new List<DetalleVista>();
                rptResultados.DataBind();
                return;
            }

            litSemaforoGeneral.Text = Semaforo.Html(registro.Evaluacion.ResultadoGeneral);

            List<DetalleVista> detalles = new List<DetalleVista>();

            foreach (EvaluacionRegla detalle in registro.Evaluacion.Detalles)
            {
                DetalleVista vista = new DetalleVista();
                vista.Descripcion = detalle.Descripcion;
                vista.Semaforo = Semaforo.Html(detalle.Resultado);
                vista.ValorEsperado = detalle.ValorEsperado;
                vista.ValorObtenido = detalle.ValorObtenido;
                vista.Mensaje = detalle.Mensaje;
                detalles.Add(vista);
            }

            rptResultados.DataSource = detalles;
            rptResultados.DataBind();

            litMensajeGeneral.Text = HttpUtility.HtmlEncode(registro.DietaId.HasValue
                ? "La comida quedó guardada en tu diario."
                : "No tenías una dieta vigente para esa fecha: la comida se guardó sin evaluación.");
        }

        /// <summary>
        /// Vuelve al formulario vacio para cargar otra comida.
        /// </summary>
        protected void btnRegistrarOtra_Click(object sender, EventArgs e)
        {
            Inicializar();
            MostrarMensaje("Podés cargar otra comida.", "success");
        }
    }
}
