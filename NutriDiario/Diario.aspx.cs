using System;
using System.Collections.Generic;
using System.Globalization;
using NutriDiario.Dominio.Enumeraciones;
using NutriDiario.Infraestructura;
using NutriDiario.Modelos;
using NutriDiario.Negocio;
using NutriDiario.Negocio.Resultados;

namespace NutriDiario
{
    /// <summary>
    /// Historial de los ultimos dias con acceso al detalle de cada uno.
    /// </summary>
    public partial class PaginaDiario : PaginaBase
    {
        /// <summary>
        /// Arma la lista de dias.
        /// </summary>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            DateTime hoy = Reloj.Hoy;
            DateTime desde = hoy.AddDays(-13);

            IList<CumplimientoDia> dias = Servicios.CrearEstadisticas().CumplimientoPorDia(UsuarioId, desde, hoy);

            Dictionary<DateTime, CumplimientoDia> porFecha = new Dictionary<DateTime, CumplimientoDia>();

            foreach (CumplimientoDia dia in dias)
            {
                porFecha[dia.Fecha.Date] = dia;
            }

            List<DiaVista> vistas = new List<DiaVista>();

            for (int i = 0; i < 14; i++)
            {
                DateTime fecha = desde.AddDays(i);
                DiaVista vista = new DiaVista();

                vista.FechaTexto = fecha.ToString("ddd d/M", CultureInfo.GetCultureInfo("es-AR"));
                vista.Link = "Default.aspx?fecha=" + Numeros.FechaIso(fecha);

                CumplimientoDia dia;

                if (porFecha.TryGetValue(fecha, out dia))
                {
                    vista.PorcentajeTexto = dia.Porcentaje + " %";
                    vista.DetalleTexto = dia.Total == 1 ? "1 comida" : dia.Total + " comidas";

                    if (dia.Porcentaje >= 70)
                    {
                        vista.ClaseDia = "dia-cumple";
                    }
                    else if (dia.Porcentaje >= 40)
                    {
                        vista.ClaseDia = "dia-parcial";
                    }
                    else
                    {
                        vista.ClaseDia = "dia-nocumple";
                    }
                }
                else
                {
                    vista.PorcentajeTexto = "—";
                    vista.DetalleTexto = "Sin registros";
                    vista.ClaseDia = "dia-vacio";
                }

                vistas.Add(vista);
            }

            rptDias.DataSource = vistas;
            rptDias.DataBind();
        }
    }
}
