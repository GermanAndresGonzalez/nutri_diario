<%@ Page Title="Registrar comida — NutriDiario" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="RegistrarComida.aspx.cs" Inherits="NutriDiario.PaginaRegistrarComida" %>

<asp:Content ID="titulo" ContentPlaceHolderID="cphTitulo" runat="server">Registrar comida — NutriDiario</asp:Content>

<asp:Content ID="cuerpo" ContentPlaceHolderID="cphContenido" runat="server">

    <asp:Panel ID="pnlFormulario" runat="server">

        <div class="mb-3">
            <h1 class="h4 mb-0">Registrar comida</h1>
            <p class="texto-suave small mb-0">Cargá lo que comiste y te decimos cómo te fue con tu plan.</p>
        </div>

        <section class="card p-3 mb-3">
            <h2 class="h6 mb-3">Datos de la comida</h2>
            <div class="row g-3">
                <div class="col-12 col-md-6">
                    <label class="form-label" for="<%= ddlTipoComida.ClientID %>">Tipo de comida</label>
                    <asp:DropDownList ID="ddlTipoComida" runat="server" CssClass="form-select" />
                </div>
                <div class="col-6 col-md-3">
                    <label class="form-label" for="<%= txtFecha.ClientID %>">Fecha</label>
                    <asp:TextBox ID="txtFecha" runat="server" TextMode="Date" CssClass="form-control" />
                </div>
                <div class="col-6 col-md-3">
                    <label class="form-label" for="<%= txtPorciones.ClientID %>">Porciones</label>
                    <asp:TextBox ID="txtPorciones" runat="server" TextMode="Number" CssClass="form-control" step="0.5" min="0.5" />
                </div>
                <div class="col-6 col-md-3">
                    <label class="form-label" for="<%= txtHoraInicio.ClientID %>">Hora de inicio</label>
                    <asp:TextBox ID="txtHoraInicio" runat="server" TextMode="Time" CssClass="form-control" />
                </div>
                <div class="col-6 col-md-3">
                    <label class="form-label" for="<%= txtHoraFin.ClientID %>">Hora de término <span class="texto-suave fw-normal">(opcional)</span></label>
                    <asp:TextBox ID="txtHoraFin" runat="server" TextMode="Time" CssClass="form-control" />
                </div>
                <div class="col-12">
                    <label class="form-label" for="<%= txtComentarios.ClientID %>">Comentarios <span class="texto-suave fw-normal">(opcional)</span></label>
                    <asp:TextBox ID="txtComentarios" runat="server" TextMode="MultiLine" Rows="2" MaxLength="1000" CssClass="form-control" placeholder="¿Algo para recordar de esta comida?"></asp:TextBox>
                </div>
            </div>
        </section>

        <section class="card p-3 mb-3">
            <div class="d-flex justify-content-between align-items-center mb-3">
                <h2 class="h6 mb-0">¿Qué comiste?</h2>
                <span class="texto-suave small" id="contadorItems">0 ítems</span>
            </div>

            <div id="listaItems"></div>

            <button type="button" class="btn btn-outline-primary btn-sm mt-1" id="btnAgregarItem">
                <i class="bi bi-plus-lg me-1"></i>Agregar otro alimento
            </button>

            <asp:HiddenField ID="hfItems" runat="server" />
        </section>

        <section class="card p-3 mb-4" id="panelComposicion">
            <h2 class="h6 mb-2">Composición del plato en vivo</h2>
            <div id="composicion" class="small texto-suave">Cargá el % del plato de cada alimento para ver la composición.</div>
        </section>

        <div class="d-grid gap-2 d-md-flex justify-content-md-end mb-4">
            <a class="btn btn-outline-secondary" href="<%: ResolveUrl("~/Default.aspx") %>">Cancelar</a>
            <asp:Button ID="btnGuardar" runat="server" CssClass="btn btn-primary" Text="Guardar" OnClick="btnGuardar_Click" />
        </div>

    </asp:Panel>

    <asp:Panel ID="pnlResultado" runat="server" Visible="false">

        <div class="mb-3">
            <h1 class="h4 mb-0">Resultado de la evaluación</h1>
            <p class="texto-suave small mb-0" id="resumenEvaluado"><asp:Literal ID="litComidaEvaluada" runat="server" /></p>
        </div>

        <section class="card p-3 mb-3">
            <div class="d-flex justify-content-between align-items-center mb-3">
                <span class="etiqueta-seccion">Resultado general</span>
                <asp:Literal ID="litSemaforoGeneral" runat="server" />
            </div>

            <asp:Repeater ID="rptResultados" runat="server">
                <ItemTemplate>
                    <div class="detalle-regla">
                        <div class="d-flex justify-content-between gap-2">
                            <span class="fw-bold"><%#: Eval("Descripcion") %></span>
                            <%# Eval("Semaforo") %>
                        </div>
                        <div class="texto-suave">Esperado: <%#: Eval("ValorEsperado") %> · Obtenido: <%#: Eval("ValorObtenido") %></div>
                        <div class="texto-suave fst-italic"><%#: Eval("Mensaje") %></div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>

            <p class="texto-suave small mb-0"><asp:Literal ID="litMensajeGeneral" runat="server" /></p>
        </section>

        <div class="d-grid gap-2 d-md-flex mb-4">
            <asp:Button ID="btnRegistrarOtra" runat="server" CssClass="btn btn-primary" Text="Registrar otra" OnClick="btnRegistrarOtra_Click" />
            <a class="btn btn-outline-primary" href="<%: ResolveUrl("~/Default.aspx") %>">Ir a Hoy</a>
        </div>

    </asp:Panel>

</asp:Content>

<asp:Content ID="scripts" ContentPlaceHolderID="cphScripts" runat="server">
    <script type="text/javascript">
        var ndDatos = <asp:Literal ID="litDatosJs" runat="server" />;

        (function () {
            var items = [];
            var contenedor = document.getElementById('listaItems');
            var hf = document.getElementById('<%= hfItems.ClientID %>');
            var contador = document.getElementById('contadorItems');
            var composicion = document.getElementById('composicion');
            var temporizadores = {};

            function leerInicial() {
                try {
                    items = JSON.parse(hf.value || '[]');
                } catch (e) {
                    items = [];
                }
                if (!items || !items.length) {
                    items = [];
                }
            }

            function opciones(lista, seleccionado) {
                var html = '';
                for (var i = 0; i < lista.length; i++) {
                    var o = lista[i];
                    html += '<option value="' + o.valor + '"' + (o.valor === seleccionado ? ' selected' : '') + '>' + o.texto + '</option>';
                }
                return html;
            }

            function render() {
                if (!items.length) {
                    contenedor.innerHTML = '<p class="texto-suave small mb-2">Todavía no agregaste alimentos.</p>';
                    actualizarResumen();
                    return;
                }

                var html = '';

                for (var i = 0; i < items.length; i++) {
                    var it = items[i];
                    html += '<div class="fila-editor">';
                    html += '<div class="d-flex justify-content-between align-items-center mb-2">';
                    html += '<span class="etiqueta-seccion">Alimento ' + (i + 1) + '</span>';
                    html += '<button type="button" class="btn btn-sm btn-link text-danger p-0" data-quitar="' + i + '"><i class="bi bi-trash me-1"></i>Quitar</button>';
                    html += '</div>';

                    html += '<div class="row g-2">';
                    html += '<div class="col-12"><label class="form-label">Nombre del alimento</label>';
                    html += '<input type="text" class="form-control" list="sug-' + i + '" data-index="' + i + '" data-campo="nombre" maxlength="100" value="' + escapar(it.nombre) + '" placeholder="Ej.: Milanesa de pollo" />';
                    html += '<datalist id="sug-' + i + '"></datalist></div>';

                    html += '<div class="col-6"><label class="form-label">Grupo</label>';
                    html += '<select class="form-select" data-index="' + i + '" data-campo="grupo">' + opciones(ndDatos.grupos, it.grupo) + '</select></div>';

                    html += '<div class="col-6"><label class="form-label">Preparación</label>';
                    html += '<select class="form-select" data-index="' + i + '" data-campo="preparacion">' + opciones(ndDatos.preparaciones, it.preparacion) + '</select></div>';

                    html += '<div class="col-6"><label class="form-label">Unidad</label>';
                    html += '<select class="form-select" data-index="' + i + '" data-campo="unidad">' + opciones(ndDatos.unidades, it.unidad) + '</select></div>';

                    html += '<div class="col-6"><label class="form-label">Cantidad</label>';
                    html += '<input type="number" class="form-control" data-index="' + i + '" data-campo="cantidad" min="0" step="1" value="' + (it.cantidad || '') + '" /></div>';

                    html += '</div></div>';
                }

                contenedor.innerHTML = html;
                actualizarResumen();
            }

            function escapar(valor) {
                if (valor === null || valor === undefined) {
                    return '';
                }
                return String(valor).replace(/&/g, '&amp;').replace(/"/g, '&quot;').replace(/</g, '&lt;').replace(/>/g, '&gt;');
            }

            function actualizarResumen() {
                contador.textContent = (items.length === 1 ? '1 ítem' : items.length + ' ítems');
                actualizarComposicion();
            }

            function actualizarComposicion() {
                var total = 0;
                var porGrupo = {};
                var nombres = {};

                for (var i = 0; i < items.length; i++) {
                    if (Number(items[i].unidad) !== 2) {
                        continue;
                    }
                    var cantidad = Number(items[i].cantidad) || 0;
                    total += cantidad;
                    var g = Number(items[i].grupo) || 0;
                    porGrupo[g] = (porGrupo[g] || 0) + cantidad;
                }

                if (total <= 0) {
                    composicion.innerHTML = 'Cargá el % del plato de cada alimento para ver la composición.';
                    return;
                }

                for (var j = 0; j < ndDatos.grupos.length; j++) {
                    nombres[ndDatos.grupos[j].valor] = ndDatos.grupos[j].texto;
                }

                var html = '';

                for (var g in porGrupo) {
                    if (!porGrupo.hasOwnProperty(g)) {
                        continue;
                    }
                    var porcentaje = Math.round((porGrupo[g] / total) * 100);
                    html += '<div class="d-flex justify-content-between py-1 border-bottom">';
                    html += '<span>' + (nombres[g] || 'Otros') + '</span>';
                    html += '<span class="mono">' + porcentaje + ' %</span>';
                    html += '</div>';
                }

                composicion.innerHTML = html;
            }

            function agregar() {
                items.push({ nombre: '', grupo: 1, preparacion: 5, cantidad: 0, unidad: 2, alimentoId: null });
                render();
            }

            function sugerir(indice, texto) {
                if (temporizadores[indice]) {
                    clearTimeout(temporizadores[indice]);
                }

                if (!texto || texto.length < 2) {
                    return;
                }

                temporizadores[indice] = setTimeout(function () {
                    fetch('Sugerencias.ashx?q=' + encodeURIComponent(texto))
                        .then(function (respuesta) { return respuesta.json(); })
                        .then(function (datos) {
                            var lista = document.getElementById('sug-' + indice);

                            if (!lista) {
                                return;
                            }

                            lista.innerHTML = '';

                            for (var i = 0; i < datos.length; i++) {
                                var opcion = document.createElement('option');
                                opcion.value = datos[i].nombre;
                                opcion.label = datos[i].grupoTexto;
                                opcion.setAttribute('data-id', datos[i].id);
                                opcion.setAttribute('data-grupo', datos[i].grupo);
                                lista.appendChild(opcion);
                            }
                        })
                        .catch(function () { });
                }, 250);
            }

            contenedor.addEventListener('input', function (e) {
                var t = e.target;
                var indice = parseInt(t.getAttribute('data-index'), 10);
                var campo = t.getAttribute('data-campo');

                if (isNaN(indice) || !campo || !items[indice]) {
                    return;
                }

                if (campo === 'cantidad') {
                    items[indice].cantidad = parseFloat(t.value.replace(',', '.')) || 0;
                    actualizarComposicion();
                    return;
                }

                items[indice][campo] = t.value;

                if (campo === 'nombre') {
                    sugerir(indice, t.value);
                    items[indice].alimentoId = null;
                }
            });

            contenedor.addEventListener('change', function (e) {
                var t = e.target;
                var indice = parseInt(t.getAttribute('data-index'), 10);
                var campo = t.getAttribute('data-campo');

                if (isNaN(indice) || !campo || !items[indice]) {
                    return;
                }

                if (campo === 'grupo' || campo === 'preparacion' || campo === 'unidad') {
                    items[indice][campo] = parseInt(t.value, 10) || 0;
                    actualizarComposicion();
                    return;
                }

                if (campo === 'nombre') {
                    items[indice].nombre = t.value;
                    completarDesdeSugerencia(indice, t.value);
                }
            });

            function completarDesdeSugerencia(indice, nombre) {
                var lista = document.getElementById('sug-' + indice);

                if (!lista || !nombre) {
                    return;
                }

                var opcionesLista = lista.getElementsByTagName('option');

                for (var i = 0; i < opcionesLista.length; i++) {
                    if (opcionesLista[i].value.toLowerCase() === nombre.toLowerCase()) {
                        var grupo = parseInt(opcionesLista[i].getAttribute('data-grupo'), 10);
                        items[indice].alimentoId = parseInt(opcionesLista[i].getAttribute('data-id'), 10);
                        items[indice].grupo = grupo;

                        var selector = contenedor.querySelector('select[data-index="' + indice + '"][data-campo="grupo"]');

                        if (selector) {
                            selector.value = String(grupo);
                        }

                        actualizarComposicion();
                        return;
                    }
                }
            }

            contenedor.addEventListener('click', function (e) {
                var boton = e.target.closest('[data-quitar]');

                if (!boton) {
                    return;
                }

                var indice = parseInt(boton.getAttribute('data-quitar'), 10);

                if (!isNaN(indice)) {
                    items.splice(indice, 1);
                    render();
                }
            });

            document.getElementById('btnAgregarItem').addEventListener('click', agregar);

            document.addEventListener('submit', function () {
                hf.value = JSON.stringify(items);
            });

            leerInicial();
            render();

            if (!items.length) {
                agregar();
            }
        })();
    </script>
</asp:Content>
