using System;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using NutriDiario.Dominio.Enumeraciones;
using NutriDiario.Infraestructura;
using NutriDiario.Negocio;
using NutriDiario.Negocio.Evaluacion;
using NutriDiario.Negocio.Resultados;
using NutriDiario.Negocio.Servicios;

namespace NutriDiario
{
    /// <summary>
    /// Pantalla de estadisticas con graficos de peso, cumplimiento y consumo.
    /// </summary>
    public partial class PaginaEstadisticas : PaginaBase
    {
        /// <summary>
        /// Calcula los indicadores y prepara los datos de los graficos.
        /// </summary>
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            DateTime hoy = Reloj.Hoy;
            DateTime desde = hoy.AddDays(-29);

            EstadisticasServicio servicio = Servicios.CrearEstadisticas();

            IList<CumplimientoDia> dias = servicio.CumplimientoPorDia(UsuarioId, desde, hoy);

            int total = 0;
            int cumple = 0;
            int parcial = 0;

            foreach (CumplimientoDia dia in dias)
            {
                total += dia.Total;
                cumple += dia.Cumple;
                parcial += dia.Parcial;
            }

            int porcentaje = CalculadoraCumplimiento.Porcentaje(cumple, parcial, total);

            litCumplimiento.Text = total > 0 ? porcentaje + " %" : "—";
            litComidas.Text = total.ToString();

            List<string> etiquetasPeso = new List<string>();
            List<decimal> valoresPeso = new List<decimal>();

            IList<PuntoPeso> pesos = servicio.EvolucionPeso(UsuarioId, hoy.AddDays(-59), hoy);

            foreach (PuntoPeso punto in pesos)
            {
                etiquetasPeso.Add(punto.Fecha.ToString("dd/MM"));
                valoresPeso.Add(punto.PesoKg);
            }

            pnlSinPeso.Visible = pesos.Count == 0;

            if (pesos.Count >= 2)
            {
                decimal variacion = pesos[pesos.Count - 1].PesoKg - pesos[0].PesoKg;
                string signo = variacion > 0 ? "+" : string.Empty;
                litVariacion.Text = signo + Numeros.Decimal(variacion) + " kg";
            }
            else
            {
                litVariacion.Text = "—";
            }

            JavaScriptSerializer serializador = new JavaScriptSerializer();

            litDatosPeso.Text = serializador.Serialize(new { labels = etiquetasPeso, valores = valoresPeso });

            List<string> etiquetasSemana = new List<string>();
            List<int> valoresSemana = new List<int>();

            IList<CumplimientoSemanal> semanas = servicio.CumplimientoSemanal(UsuarioId, 8);

            for (int i = 0; i < semanas.Count; i++)
            {
                etiquetasSemana.Add("Sem " + (i + 1).ToString());
                valoresSemana.Add(semanas[i].Porcentaje);
            }

            pnlSinCumplimiento.Visible = valoresSemana.Count == 0;
            litDatosCumplimiento.Text = serializador.Serialize(new { labels = etiquetasSemana, valores = valoresSemana });

            List<string> etiquetasConsumo = new List<string>();
            List<int> valoresConsumo = new List<int>();

            IList<ConsumoGrupo> consumo = servicio.ConsumoPorGrupo(UsuarioId, desde, hoy);

            foreach (ConsumoGrupo grupo in consumo)
            {
                etiquetasConsumo.Add(Etiquetas.Grupo(grupo.Grupo));
                valoresConsumo.Add(grupo.Cantidad);
            }

            pnlSinConsumo.Visible = valoresConsumo.Count == 0;
            litDatosConsumo.Text = serializador.Serialize(new { labels = etiquetasConsumo, valores = valoresConsumo });
        }
    }
}
