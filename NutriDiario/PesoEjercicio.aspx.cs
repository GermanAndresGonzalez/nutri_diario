using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using NutriDiario.Dominio.Entidades;
using NutriDiario.Dominio.Enumeraciones;
using NutriDiario.Infraestructura;
using NutriDiario.Modelos;
using NutriDiario.Negocio;
using NutriDiario.Negocio.Validacion;

namespace NutriDiario
{
    /// <summary>
    /// Pantalla de peso y ejercicio: registros del dispositivo.
    /// </summary>
    public partial class PaginaPesoEjercicio : PaginaBase
    {
        /// <summary>
        /// Prepara listas y datos en la primera carga.
        /// </summary>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Numeros.Cargar(ddlTipoEjercicio, Listas.TiposEjercicio());
                Numeros.Cargar(ddlIntensidad, Listas.Intensidades());

                txtFechaPeso.Text = Numeros.FechaIso(Reloj.Hoy);
                txtPeso.Text = string.Empty;
                txtDuracion.Text = "30";

                CargarPesos();
                CargarEjercicios();
            }
        }

        /// <summary>
        /// Registra un peso del dispositivo.
        /// </summary>
        protected void btnRegistrarPeso_Click(object sender, EventArgs e)
        {
            DateTime fecha;
            decimal kilos;

            if (!DateTime.TryParseExact(txtFechaPeso.Text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out fecha))
            {
                MostrarMensaje("La fecha del peso no es válida.", "danger");
                return;
            }

            if (!Numeros.TryDecimal(txtPeso.Text, out kilos))
            {
                MostrarMensaje("El peso no es válido.", "danger");
                return;
            }

            RegistroPeso registro = new RegistroPeso();
            registro.UsuarioId = UsuarioId;
            registro.Fecha = fecha;
            registro.PesoKg = kilos;
            registro.Nota = txtNota.Text.Trim();

            try
            {
                Servicios.CrearSeguimiento().RegistrarPeso(registro, UsuarioId);
                MostrarMensaje("Peso registrado.", "success");
                txtPeso.Text = string.Empty;
                txtNota.Text = string.Empty;
                CargarPesos();
            }
            catch (ValidacionException ex)
            {
                MostrarErrores(ex);
            }
        }

        /// <summary>
        /// Registra un ejercicio del dispositivo.
        /// </summary>
        protected void btnRegistrarEjercicio_Click(object sender, EventArgs e)
        {
            int duracion;

            if (!Numeros.TryEntero(txtDuracion.Text, out duracion))
            {
                MostrarMensaje("La duración no es válida.", "danger");
                return;
            }

            Ejercicio ejercicio = new Ejercicio();
            ejercicio.UsuarioId = UsuarioId;
            ejercicio.Fecha = Reloj.Hoy;
            ejercicio.Tipo = (TipoEjercicio)int.Parse(ddlTipoEjercicio.SelectedValue, CultureInfo.InvariantCulture);
            ejercicio.DuracionMinutos = duracion;
            ejercicio.Intensidad = (IntensidadEjercicio)int.Parse(ddlIntensidad.SelectedValue, CultureInfo.InvariantCulture);
            ejercicio.Comentarios = txtComentarioEjercicio.Text.Trim();

            try
            {
                Servicios.CrearSeguimiento().RegistrarEjercicio(ejercicio, UsuarioId);
                MostrarMensaje("Ejercicio registrado.", "success");
                txtComentarioEjercicio.Text = string.Empty;
                CargarEjercicios();
            }
            catch (ValidacionException ex)
            {
                MostrarErrores(ex);
            }
        }

        /// <summary>
        /// Elimina un ejercicio del listado.
        /// </summary>
        protected void rptEjercicios_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "Eliminar")
            {
                return;
            }

            int id;

            if (int.TryParse(Convert.ToString(e.CommandArgument, CultureInfo.InvariantCulture), out id) && id > 0)
            {
                Servicios.CrearSeguimiento().EliminarEjercicio(id, UsuarioId);
                MostrarMensaje("Ejercicio eliminado.", "success");
            }

            CargarEjercicios();
        }

        /// <summary>
        /// Carga los ultimos dos meses de peso.
        /// </summary>
        private void CargarPesos()
        {
            List<PesoVista> vistas = new List<PesoVista>();

            IList<RegistroPeso> registros = Servicios.CrearSeguimiento().ListarPesos(UsuarioId, Reloj.Hoy.AddDays(-56), Reloj.Hoy);

            for (int i = registros.Count - 1; i >= 0; i--)
            {
                PesoVista vista = new PesoVista();
                vista.FechaTexto = Numeros.FechaCorta(registros[i].Fecha);
                vista.PesoTexto = Numeros.Decimal(registros[i].PesoKg) + " kg";
                vista.Nota = registros[i].Nota;
                vistas.Add(vista);
            }

            rptPesos.DataSource = vistas;
            rptPesos.DataBind();
            pnlSinPesos.Visible = vistas.Count == 0;
        }

        /// <summary>
        /// Carga los ultimos dos meses de ejercicios.
        /// </summary>
        private void CargarEjercicios()
        {
            List<EjercicioListaVista> vistas = new List<EjercicioListaVista>();

            IList<Ejercicio> ejercicios = Servicios.CrearSeguimiento().ListarEjercicios(UsuarioId, Reloj.Hoy.AddDays(-56), Reloj.Hoy);

            for (int i = ejercicios.Count - 1; i >= 0; i--)
            {
                EjercicioListaVista vista = new EjercicioListaVista();
                vista.Id = ejercicios[i].Id;
                vista.FechaTexto = Numeros.FechaCorta(ejercicios[i].Fecha);
                vista.TipoTexto = NombreTipo(ejercicios[i].Tipo);
                vista.DuracionTexto = ejercicios[i].DuracionMinutos + " min";
                vista.IntensidadTexto = NombreIntensidad(ejercicios[i].Intensidad);
                vista.Comentario = ejercicios[i].Comentarios;
                vistas.Add(vista);
            }

            rptEjercicios.DataSource = vistas;
            rptEjercicios.DataBind();
            pnlSinEjercicios.Visible = vistas.Count == 0;
        }

        /// <summary>
        /// Nombre visible del tipo de ejercicio.
        /// </summary>
        private static string NombreTipo(TipoEjercicio tipo)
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
        /// Nombre visible de la intensidad.
        /// </summary>
        private static string NombreIntensidad(IntensidadEjercicio intensidad)
        {
            switch (intensidad)
            {
                case IntensidadEjercicio.Baja:
                    return "Baja";
                case IntensidadEjercicio.Media:
                    return "Media";
                default:
                    return "Alta";
            }
        }
    }

}
