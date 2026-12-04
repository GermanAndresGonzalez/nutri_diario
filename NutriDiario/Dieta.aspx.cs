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
    /// Pantalla de dietas: listado e edicion del plan con sus protocolos,
    /// reglas y restricciones.
    /// </summary>
    public partial class PaginaDieta : PaginaBase
    {
        /// <summary>
        /// Carga el listado y el formulario.
        /// </summary>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarListado();

                int id;

                if (int.TryParse(Request.QueryString["id"], out id) && id > 0)
                {
                    CargarDieta(id);
                }
                else
                {
                    IniciarNueva();
                }
            }
        }

        /// <summary>
        /// Lista las dietas del dispositivo.
        /// </summary>
        private void CargarListado()
        {
            List<DietaListaVista> vistas = new List<DietaListaVista>();

            foreach (Dieta dieta in Servicios.CrearDieta().Listar(UsuarioId))
            {
                DietaListaVista vista = new DietaListaVista();
                vista.Id = dieta.Id;
                vista.Nombre = dieta.Nombre;
                vista.ChipActiva = dieta.Activa ? "<span class=\"chip chip-soft ms-1\"><i class=\"bi bi-check2\"></i>Activa</span>" : string.Empty;
                vista.FechasTexto = dieta.FechaFin.HasValue
                    ? Numeros.FechaCorta(dieta.FechaInicio) + " al " + Numeros.FechaCorta(dieta.FechaFin.Value)
                    : Numeros.FechaCorta(dieta.FechaInicio) + " · sin fecha de fin";

                StringBuilder resumen = new StringBuilder();
                resumen.Append(dieta.Protocolos.Count).Append(dieta.Protocolos.Count == 1 ? " protocolo" : " protocolos");
                resumen.Append(" · ").Append(dieta.Reglas.Count).Append(dieta.Reglas.Count == 1 ? " regla" : " reglas");
                resumen.Append(" · ").Append(dieta.Restricciones.Count).Append(dieta.Restricciones.Count == 1 ? " restricción" : " restricciones");
                vista.ResumenTexto = resumen.ToString();

                vistas.Add(vista);
            }

            rptDietas.DataSource = vistas;
            rptDietas.DataBind();

            pnlSinDietas.Visible = vistas.Count == 0;
        }

        /// <summary>
        /// Deja el formulario listo para una dieta nueva.
        /// </summary>
        private void IniciarNueva()
        {
            hfDietaId.Value = "0";
            litTituloFormulario.Text = "Nueva dieta";

            txtNombre.Text = string.Empty;
            txtNutricionista.Text = string.Empty;
            txtFechaInicio.Text = Numeros.FechaIso(Reloj.Hoy);
            txtFechaFin.Text = string.Empty;
            txtObservaciones.Text = string.Empty;
            chkActiva.Checked = true;

            hfProtocolos.Value = "[]";
            hfReglas.Value = "[]";
            hfRestricciones.Value = "[]";

            litDatosJs.Text = SerializarDatos();
        }

        /// <summary>
        /// Carga una dieta existente en el formulario.
        /// </summary>
        private void CargarDieta(int id)
        {
            Dieta dieta = Servicios.CrearDieta().ObtenerPorId(id, UsuarioId);

            if (dieta == null)
            {
                IniciarNueva();
                MostrarMensaje("No encontramos esa dieta.", "warning");
                return;
            }

            hfDietaId.Value = dieta.Id.ToString(CultureInfo.InvariantCulture);
            litTituloFormulario.Text = "Editar dieta";

            txtNombre.Text = dieta.Nombre;
            txtNutricionista.Text = dieta.Nutricionista;
            txtFechaInicio.Text = Numeros.FechaIso(dieta.FechaInicio);
            txtFechaFin.Text = dieta.FechaFin.HasValue ? Numeros.FechaIso(dieta.FechaFin.Value) : string.Empty;
            txtObservaciones.Text = dieta.Observaciones;
            chkActiva.Checked = dieta.Activa;

            hfProtocolos.Value = SerializarProtocolos(dieta);
            hfReglas.Value = SerializarReglas(dieta);
            hfRestricciones.Value = SerializarRestricciones(dieta, UsuarioId);

            litDatosJs.Text = SerializarDatos();
        }

        /// <summary>
        /// Serializa los protocolos de la dieta para el JavaScript.
        /// </summary>
        private static string SerializarProtocolos(Dieta dieta)
        {
            List<ProtocoloJson> lista = new List<ProtocoloJson>();

            foreach (Protocolo protocolo in dieta.Protocolos)
            {
                ProtocoloJson json = new ProtocoloJson();
                json.tipo = (int)protocolo.Tipo;
                json.nombre = protocolo.Nombre;
                json.ventanaInicio = protocolo.VentanaInicio.HasValue ? Numeros.HoraIso(protocolo.VentanaInicio.Value) : string.Empty;
                json.ventanaFin = protocolo.VentanaFin.HasValue ? Numeros.HoraIso(protocolo.VentanaFin.Value) : string.Empty;

                foreach (HorarioComida horario in protocolo.Horarios)
                {
                    HorarioJson horarioJson = new HorarioJson();
                    horarioJson.tipoComida = (int)horario.TipoComida;
                    horarioJson.hora = Numeros.HoraIso(horario.Hora);
                    horarioJson.tolerancia = horario.ToleranciaMinutos;
                    json.horarios.Add(horarioJson);
                }

                lista.Add(json);
            }

            return new JavaScriptSerializer().Serialize(lista);
        }

        /// <summary>
        /// Serializa las reglas de la dieta para el JavaScript.
        /// </summary>
        private static string SerializarReglas(Dieta dieta)
        {
            List<ReglaJson> lista = new List<ReglaJson>();

            foreach (ReglaComposicion regla in dieta.Reglas)
            {
                ReglaJson json = new ReglaJson();
                json.tipoComida = regla.TipoComida.HasValue ? (int)regla.TipoComida.Value : 0;
                json.grupo = (int)regla.Grupo;
                json.porcentajeObjetivo = regla.PorcentajeObjetivo;
                json.toleranciaPorcentual = regla.ToleranciaPorcentual;
                json.modo = (int)regla.Modo;
                lista.Add(json);
            }

            return new JavaScriptSerializer().Serialize(lista);
        }

        /// <summary>
        /// Serializa las restricciones de la dieta para el JavaScript.
        /// </summary>
        private static string SerializarRestricciones(Dieta dieta, Guid usuarioId)
        {
            List<RestriccionJson> lista = new List<RestriccionJson>();
            Dictionary<int, Alimento> catalogo = new Dictionary<int, Alimento>();

            foreach (Alimento alimento in Servicios.CrearDiario().ListarAlimentos(usuarioId))
            {
                if (alimento != null && !catalogo.ContainsKey(alimento.Id))
                {
                    catalogo.Add(alimento.Id, alimento);
                }
            }

            foreach (Restriccion restriccion in dieta.Restricciones)
            {
                RestriccionJson json = new RestriccionJson();
                json.tipo = (int)restriccion.Tipo;
                json.descripcion = restriccion.Descripcion;
                json.alimentoId = restriccion.AlimentoId;
                json.alimentoNombre = string.Empty;

                Alimento elegido;

                if (restriccion.AlimentoId.HasValue && catalogo.TryGetValue(restriccion.AlimentoId.Value, out elegido))
                {
                    json.alimentoNombre = elegido.Nombre;
                    json.alimentoGrupo = (int)elegido.Grupo;
                }
                json.grupo = restriccion.Grupo.HasValue ? (int)restriccion.Grupo.Value : 0;
                json.preparacion = restriccion.Preparacion.HasValue ? (int)restriccion.Preparacion.Value : 0;
                json.tipoComida = restriccion.TipoComida.HasValue ? (int)restriccion.TipoComida.Value : 0;
                json.horaDesde = restriccion.HoraDesde.HasValue ? Numeros.HoraIso(restriccion.HoraDesde.Value) : string.Empty;
                json.horaHasta = restriccion.HoraHasta.HasValue ? Numeros.HoraIso(restriccion.HoraHasta.Value) : string.Empty;
                json.maximoPorSemana = restriccion.MaximoPorSemana;
                lista.Add(json);
            }

            return new JavaScriptSerializer().Serialize(lista);
        }

        /// <summary>
        /// Serializa las listas de opciones para el JavaScript de la pagina.
        /// </summary>
        private static string SerializarDatos()
        {
            JavaScriptSerializer serializador = new JavaScriptSerializer();

            return serializador.Serialize(new
            {
                tiposComida = Opciones(Listas.TiposComida()),
                grupos = Opciones(Listas.Grupos()),
                preparaciones = Opciones(Listas.Preparaciones()),
                tiposProtocolo = Opciones(Listas.TiposProtocolo()),
                modos = Opciones(Listas.Modos()),
                tiposRestriccion = Opciones(Listas.TiposRestriccion())
            });
        }

        /// <summary>
        /// Convierte opciones en objetos simples para JSON.
        /// </summary>
        private static List<object> Opciones(IList<Opcion> opciones)
        {
            List<object> lista = new List<object>();

            foreach (Opcion opcion in opciones)
            {
                lista.Add(new { valor = opcion.Valor, texto = opcion.Texto });
            }

            return lista;
        }

        /// <summary>
        /// Guarda la dieta con sus hijas.
        /// </summary>
        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            DateTime fechaInicio;
            DateTime fechaFin = DateTime.MinValue;
            bool tieneFin = !string.IsNullOrWhiteSpace(txtFechaFin.Text);
            int id;

            if (!DateTime.TryParseExact(txtFechaInicio.Text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out fechaInicio))
            {
                MostrarMensaje("La fecha de inicio no es válida.", "danger");
                return;
            }

            if (tieneFin && !DateTime.TryParseExact(txtFechaFin.Text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out fechaFin))
            {
                MostrarMensaje("La fecha de fin no es válida.", "danger");
                return;
            }

            Dieta dieta = new Dieta();
            int.TryParse(hfDietaId.Value, out id);
            dieta.Id = id;
            dieta.UsuarioId = UsuarioId;
            dieta.Nombre = txtNombre.Text.Trim();
            dieta.Nutricionista = txtNutricionista.Text.Trim();
            dieta.FechaInicio = fechaInicio;
            dieta.FechaFin = tieneFin ? (DateTime?)fechaFin : null;
            dieta.Observaciones = txtObservaciones.Text.Trim();
            dieta.Activa = chkActiva.Checked;

            JavaScriptSerializer serializador = new JavaScriptSerializer();

            List<ProtocoloJson> protocolos;
            List<ReglaJson> reglas;
            List<RestriccionJson> restricciones;

            try
            {
                protocolos = serializador.Deserialize<List<ProtocoloJson>>(string.IsNullOrEmpty(hfProtocolos.Value) ? "[]" : hfProtocolos.Value);
                reglas = serializador.Deserialize<List<ReglaJson>>(string.IsNullOrEmpty(hfReglas.Value) ? "[]" : hfReglas.Value);
                restricciones = serializador.Deserialize<List<RestriccionJson>>(string.IsNullOrEmpty(hfRestricciones.Value) ? "[]" : hfRestricciones.Value);
            }
            catch (ArgumentException)
            {
                MostrarMensaje("No se pudieron leer los protocolos, reglas o restricciones. Volvé a intentarlo.", "danger");
                return;
            }

            if (!CargarProtocolos(dieta, protocolos) || !CargarReglas(dieta, reglas) || !CargarRestricciones(dieta, restricciones))
            {
                return;
            }

            try
            {
                int guardada = Servicios.CrearDieta().Guardar(dieta, UsuarioId);
                MostrarMensaje("Dieta guardada.", "success");
                CargarListado();
                CargarDieta(guardada);
            }
            catch (ValidacionException ex)
            {
                MostrarErrores(ex);
            }
        }

        /// <summary>
        /// Convierte los protocolos JSON en entidades.
        /// </summary>
        private bool CargarProtocolos(Dieta dieta, List<ProtocoloJson> protocolos)
        {
            if (protocolos == null)
            {
                return true;
            }

            foreach (ProtocoloJson json in protocolos)
            {
                if (!Enum.IsDefined(typeof(TipoProtocolo), json.tipo))
                {
                    MostrarMensaje("Revisá el tipo de los protocolos.", "danger");
                    return false;
                }

                Protocolo protocolo = new Protocolo();
                protocolo.Tipo = (TipoProtocolo)json.tipo;
                protocolo.Nombre = json.nombre;
                protocolo.VentanaInicio = LeerHora(json.ventanaInicio);
                protocolo.VentanaFin = LeerHora(json.ventanaFin);

                if (json.horarios != null)
                {
                    foreach (HorarioJson horarioJson in json.horarios)
                    {
                        if (!Enum.IsDefined(typeof(TipoComida), horarioJson.tipoComida))
                        {
                            MostrarMensaje("Revisá los tipos de comida de los horarios.", "danger");
                            return false;
                        }

                        TimeSpan hora;

                        if (!Numeros.TryHora(horarioJson.hora, out hora))
                        {
                            MostrarMensaje("Revisá las horas de los horarios fijos.", "danger");
                            return false;
                        }

                        HorarioComida horario = new HorarioComida();
                        horario.TipoComida = (TipoComida)horarioJson.tipoComida;
                        horario.Hora = hora;
                        horario.ToleranciaMinutos = horarioJson.tolerancia;
                        protocolo.Horarios.Add(horario);
                    }
                }

                dieta.Protocolos.Add(protocolo);
            }

            return true;
        }

        /// <summary>
        /// Convierte las reglas JSON en entidades.
        /// </summary>
        private bool CargarReglas(Dieta dieta, List<ReglaJson> reglas)
        {
            if (reglas == null)
            {
                return true;
            }

            foreach (ReglaJson json in reglas)
            {
                if (!Enum.IsDefined(typeof(GrupoAlimentario), json.grupo) ||
                    !Enum.IsDefined(typeof(ModoMedicion), json.modo) ||
                    (json.tipoComida != 0 && !Enum.IsDefined(typeof(TipoComida), json.tipoComida)))
                {
                    MostrarMensaje("Revisá el grupo, el modo o la comida de las reglas.", "danger");
                    return false;
                }

                ReglaComposicion regla = new ReglaComposicion();
                regla.TipoComida = json.tipoComida == 0 ? (TipoComida?)null : (TipoComida)json.tipoComida;
                regla.Grupo = (GrupoAlimentario)json.grupo;
                regla.PorcentajeObjetivo = json.porcentajeObjetivo;
                regla.ToleranciaPorcentual = json.toleranciaPorcentual;
                regla.Modo = (ModoMedicion)json.modo;
                dieta.Reglas.Add(regla);
            }

            return true;
        }

        /// <summary>
        /// Convierte las restricciones JSON en entidades.
        /// </summary>
        private bool CargarRestricciones(Dieta dieta, List<RestriccionJson> restricciones)
        {
            if (restricciones == null)
            {
                return true;
            }

            foreach (RestriccionJson json in restricciones)
            {
                if (!Enum.IsDefined(typeof(TipoRestriccion), json.tipo))
                {
                    MostrarMensaje("Revisá el tipo de las restricciones.", "danger");
                    return false;
                }

                if ((json.tipo == (int)TipoRestriccion.AlimentoProhibido || json.tipo == (int)TipoRestriccion.AlimentoLimitado || json.tipo == (int)TipoRestriccion.FrecuenciaMaximaSemanal) &&
                    !json.alimentoId.HasValue &&
                    !string.IsNullOrWhiteSpace(json.alimentoNombre))
                {
                    MostrarMensaje("Elegí un alimento del catálogo o un grupo para la restricción \"" + json.descripcion + "\".", "danger");
                    return false;
                }

                Restriccion restriccion = new Restriccion();
                restriccion.Tipo = (TipoRestriccion)json.tipo;
                restriccion.Descripcion = json.descripcion;
                restriccion.AlimentoId = json.alimentoId;
                restriccion.Grupo = json.grupo.HasValue && json.grupo.Value > 0 ? (GrupoAlimentario?)json.grupo.Value : null;
                restriccion.Preparacion = json.preparacion.HasValue && json.preparacion.Value > 0 ? (Preparacion?)json.preparacion.Value : null;
                restriccion.TipoComida = json.tipoComida.HasValue && json.tipoComida.Value > 0 ? (TipoComida?)json.tipoComida.Value : null;
                restriccion.HoraDesde = LeerHora(json.horaDesde);
                restriccion.HoraHasta = LeerHora(json.horaHasta);
                restriccion.MaximoPorSemana = json.maximoPorSemana.HasValue && json.maximoPorSemana.Value > 0 ? json.maximoPorSemana : null;

                dieta.Restricciones.Add(restriccion);
            }

            return true;
        }

        /// <summary>
        /// Convierte un texto HH:mm en TimeSpan, o null si esta vacio.
        /// </summary>
        private static TimeSpan? LeerHora(string texto)
        {
            TimeSpan hora;

            if (string.IsNullOrWhiteSpace(texto) || !Numeros.TryHora(texto, out hora))
            {
                return null;
            }

            return hora;
        }

        /// <summary>
        /// Activa o elimina una dieta del listado.
        /// </summary>
        protected void rptDietas_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)
        {
            int id;
            int.TryParse(Convert.ToString(e.CommandArgument, CultureInfo.InvariantCulture), out id);

            if (id <= 0)
            {
                return;
            }

            if (e.CommandName == "Activar")
            {
                Servicios.CrearDieta().Activar(id, UsuarioId);
                MostrarMensaje("Dieta activada.", "success");
            }
            else if (e.CommandName == "Eliminar")
            {
                Servicios.CrearDieta().Eliminar(id, UsuarioId);
                MostrarMensaje("Dieta eliminada.", "success");

                int actual;
                int.TryParse(hfDietaId.Value, out actual);

                if (actual == id)
                {
                    IniciarNueva();
                }
            }

            CargarListado();
        }
    }
}
