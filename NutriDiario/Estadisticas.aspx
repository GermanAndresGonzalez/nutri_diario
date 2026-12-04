<%@ Page Title="Estadísticas — NutriDiario" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Estadisticas.aspx.cs" Inherits="NutriDiario.PaginaEstadisticas" %>

<asp:Content ID="titulo" ContentPlaceHolderID="cphTitulo" runat="server">Estadísticas — NutriDiario</asp:Content>

<asp:Content ID="cuerpo" ContentPlaceHolderID="cphContenido" runat="server">

    <div class="mb-3">
        <h1 class="h4 mb-0">Estadísticas</h1>
        <p class="texto-suave small mb-0">Resumen de cumplimiento, peso y hábitos de los últimos 30 días.</p>
    </div>

    <div class="row g-2 mb-3">
        <div class="col-6 col-md-4">
            <div class="card p-3 h-100">
                <div class="etiqueta-seccion">Cumplimiento</div>
                <div class="resumen-numero"><asp:Literal ID="litCumplimiento" runat="server" /></div>
                <div class="small texto-suave">Promedio del período</div>
            </div>
        </div>
        <div class="col-6 col-md-4">
            <div class="card p-3 h-100">
                <div class="etiqueta-seccion">Comidas</div>
                <div class="resumen-numero"><asp:Literal ID="litComidas" runat="server" /></div>
                <div class="small texto-suave">Registradas y evaluadas</div>
            </div>
        </div>
        <div class="col-12 col-md-4">
            <div class="card p-3 h-100">
                <div class="etiqueta-seccion">Variación de peso</div>
                <div class="resumen-numero"><asp:Literal ID="litVariacion" runat="server" /></div>
                <div class="small texto-suave">Últimos 60 días</div>
            </div>
        </div>
    </div>

    <section class="card p-3 mb-3">
        <h2 class="h6 mb-2">Evolución del peso</h2>
        <asp:Panel ID="pnlSinPeso" runat="server" Visible="false" CssClass="texto-suave small">Todavía no hay registros de peso en el período.</asp:Panel>
        <canvas id="graficoPeso" height="170"></canvas>
    </section>

    <section class="card p-3 mb-3">
        <h2 class="h6 mb-2">Cumplimiento semanal</h2>
        <asp:Panel ID="pnlSinCumplimiento" runat="server" Visible="false" CssClass="texto-suave small">Todavía no hay comidas evaluadas en las últimas semanas.</asp:Panel>
        <canvas id="graficoCumplimiento" height="170"></canvas>
    </section>

    <section class="card p-3 mb-4">
        <h2 class="h6 mb-2">Distribución por grupo alimentario</h2>
        <asp:Panel ID="pnlSinConsumo" runat="server" Visible="false" CssClass="texto-suave small">Todavía no hay alimentos registrados en el período.</asp:Panel>
        <canvas id="graficoConsumo" height="220"></canvas>
    </section>

</asp:Content>

<asp:Content ID="scripts" ContentPlaceHolderID="cphScripts" runat="server">
    <script src="https://cdn.jsdelivr.net/npm/chart.js@4.4.1/dist/chart.umd.min.js"></script>
    <script type="text/javascript">
        var datosPeso = <asp:Literal ID="litDatosPeso" runat="server" />;
        var datosCumplimiento = <asp:Literal ID="litDatosCumplimiento" runat="server" />;
        var datosConsumo = <asp:Literal ID="litDatosConsumo" runat="server" />;

        (function () {
            var verde = '#3A5A44';
            var verdeClaro = 'rgba(58, 90, 68, 0.15)';
            var exito = '#026D37';
            var aviso = '#904D00';
            var error = '#AA3436';
            var gris = '#C2C8C0';

            if (typeof Chart === 'undefined') {
                return;
            }

            if (datosPeso.valores.length) {
                new Chart(document.getElementById('graficoPeso'), {
                    type: 'line',
                    data: {
                        labels: datosPeso.labels,
                        datasets: [{
                            label: 'Peso (kg)',
                            data: datosPeso.valores,
                            borderColor: verde,
                            backgroundColor: verdeClaro,
                            tension: 0.3,
                            fill: true,
                            pointRadius: 3
                        }]
                    },
                    options: {
                        responsive: true,
                        plugins: { legend: { display: false } },
                        scales: { y: { ticks: { callback: function (v) { return v + ' kg'; } } } }
                    }
                });
            }

            if (datosCumplimiento.valores.length) {
                new Chart(document.getElementById('graficoCumplimiento'), {
                    type: 'bar',
                    data: {
                        labels: datosCumplimiento.labels,
                        datasets: [{
                            label: 'Cumplimiento (%)',
                            data: datosCumplimiento.valores,
                            backgroundColor: verde,
                            borderRadius: 8
                        }]
                    },
                    options: {
                        responsive: true,
                        plugins: { legend: { display: false } },
                        scales: { y: { beginAtZero: true, max: 100, ticks: { callback: function (v) { return v + ' %'; } } } }
                    }
                });
            }

            if (datosConsumo.valores.length) {
                new Chart(document.getElementById('graficoConsumo'), {
                    type: 'doughnut',
                    data: {
                        labels: datosConsumo.labels,
                        datasets: [{
                            data: datosConsumo.valores,
                            backgroundColor: [verde, exito, aviso, error, '#55624F', '#7E4600', '#D8E7CE', gris],
                            borderWidth: 0
                        }]
                    },
                    options: {
                        responsive: true,
                        plugins: { legend: { position: 'bottom' } }
                    }
                });
            }
        })();
    </script>
</asp:Content>
