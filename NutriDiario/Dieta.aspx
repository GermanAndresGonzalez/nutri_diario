<%@ Page Title="Dieta — NutriDiario" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Dieta.aspx.cs" Inherits="NutriDiario.PaginaDieta" %>

<asp:Content ID="titulo" ContentPlaceHolderID="cphTitulo" runat="server">Dieta — NutriDiario</asp:Content>

<asp:Content ID="cuerpo" ContentPlaceHolderID="cphContenido" runat="server">

    <div class="d-flex justify-content-between align-items-start mb-3 gap-2">
        <div>
            <h1 class="h4 mb-0">Dieta</h1>
            <p class="texto-suave small mb-0">Configurá el plan indicado por tu nutricionista.</p>
        </div>
        <a class="btn btn-outline-primary btn-sm" href="<%: ResolveUrl("~/Dieta.aspx") %>"><i class="bi bi-plus-lg me-1"></i>Nueva</a>
    </div>

    <section class="mb-3">
        <h2 class="h6 mb-2">Mis dietas</h2>

        <asp:Repeater ID="rptDietas" runat="server" OnItemCommand="rptDietas_ItemCommand">
            <ItemTemplate>
                <article class="card p-3 mb-2">
                    <div class="d-flex justify-content-between align-items-start gap-2">
                        <div>
                            <div class="d-flex align-items-center gap-2 mb-1">
                                <span class="fw-bold"><%#: Eval("Nombre") %></span>
                                <%# Eval("ChipActiva") %>
                            </div>
                            <div class="small texto-suave"><%#: Eval("FechasTexto") %></div>
                            <div class="small texto-suave"><%#: Eval("ResumenTexto") %></div>
                        </div>
                        <div class="text-end">
                            <asp:HyperLink runat="server" CssClass="btn btn-sm btn-outline-primary" NavigateUrl='<%# "Dieta.aspx?id=" + Eval("Id") %>'><i class="bi bi-pencil me-1"></i>Editar</asp:HyperLink>
                        </div>
                    </div>
                    <div class="d-flex gap-2 mt-2">
                        <asp:LinkButton ID="btnActivar" runat="server" CssClass="btn btn-sm btn-outline-success" CommandName="Activar" CommandArgument='<%# Eval("Id") %>'><i class="bi bi-check2-circle me-1"></i>Activar</asp:LinkButton>
                        <asp:LinkButton ID="btnEliminar" runat="server" CssClass="btn btn-sm btn-outline-danger" CommandName="Eliminar" CommandArgument='<%# Eval("Id") %>' OnClientClick="return confirm('¿Eliminar esta dieta? Se borran sus reglas, restricciones y protocolos.');"><i class="bi bi-trash me-1"></i>Eliminar</asp:LinkButton>
                    </div>
                </article>
            </ItemTemplate>
        </asp:Repeater>

        <asp:Panel ID="pnlSinDietas" runat="server" Visible="false" CssClass="card p-3 texto-suave small">
            Todavía no cargaste ninguna dieta.
        </asp:Panel>
    </section>

    <section class="card p-3 mb-4">
        <div class="d-flex justify-content-between align-items-center mb-3">
            <h2 class="h6 mb-0"><asp:Literal ID="litTituloFormulario" runat="server" /></h2>
            <asp:HiddenField ID="hfDietaId" runat="server" Value="0" />
        </div>

        <ul class="nav nav-tabs mb-3" role="tablist">
            <li class="nav-item" role="presentation">
                <button class="nav-link active" id="tabGeneral" data-bs-toggle="tab" data-bs-target="#paneGeneral" type="button" role="tab">General</button>
            </li>
            <li class="nav-item" role="presentation">
                <button class="nav-link" id="tabProtocolos" data-bs-toggle="tab" data-bs-target="#paneProtocolos" type="button" role="tab">Protocolos</button>
            </li>
            <li class="nav-item" role="presentation">
                <button class="nav-link" id="tabReglas" data-bs-toggle="tab" data-bs-target="#paneReglas" type="button" role="tab">Reglas</button>
            </li>
            <li class="nav-item" role="presentation">
                <button class="nav-link" id="tabRestricciones" data-bs-toggle="tab" data-bs-target="#paneRestricciones" type="button" role="tab">Restricciones</button>
            </li>
        </ul>

        <div class="tab-content">

            <div class="tab-pane fade show active" id="paneGeneral" role="tabpanel">
                <div class="row g-3">
                    <div class="col-12 col-md-6">
                        <label class="form-label" for="<%= txtNombre.ClientID %>">Nombre de la dieta</label>
                        <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" MaxLength="100" placeholder="Ej.: Ayuno 16:8 + plato balanceado" />
                    </div>
                    <div class="col-12 col-md-6">
                        <label class="form-label" for="<%= txtNutricionista.ClientID %>">Nutricionista</label>
                        <asp:TextBox ID="txtNutricionista" runat="server" CssClass="form-control" MaxLength="100" />
                    </div>
                    <div class="col-6 col-md-3">
                        <label class="form-label" for="<%= txtFechaInicio.ClientID %>">Fecha de inicio</label>
                        <asp:TextBox ID="txtFechaInicio" runat="server" TextMode="Date" CssClass="form-control" />
                    </div>
                    <div class="col-6 col-md-3">
                        <label class="form-label" for="<%= txtFechaFin.ClientID %>">Fecha de fin</label>
                        <asp:TextBox ID="txtFechaFin" runat="server" TextMode="Date" CssClass="form-control" />
                    </div>
                    <div class="col-12">
                        <label class="form-label" for="<%= txtObservaciones.ClientID %>">Observaciones</label>
                        <asp:TextBox ID="txtObservaciones" runat="server" TextMode="MultiLine" Rows="3" MaxLength="1000" CssClass="form-control" placeholder="Indicaciones generales del nutricionista"></asp:TextBox>
                    </div>
                    <div class="col-12">
                        <div class="form-check">
                            <asp:CheckBox ID="chkActiva" runat="server" CssClass="form-check-input" />
                            <label class="form-check-label" for="<%= chkActiva.ClientID %>">Dejar esta dieta como activa</label>
                        </div>
                    </div>
                </div>
            </div>

            <div class="tab-pane fade" id="paneProtocolos" role="tabpanel">
                <p class="small texto-suave">Definí si la dieta tiene ayuno intermitente, horarios fijos o esquema libre.</p>
                <div id="listaProtocolos"></div>
                <button type="button" class="btn btn-outline-primary btn-sm" id="btnAgregarProtocolo"><i class="bi bi-plus-lg me-1"></i>Agregar protocolo</button>
                <asp:HiddenField ID="hfProtocolos" runat="server" Value="[]" />
            </div>

            <div class="tab-pane fade" id="paneReglas" role="tabpanel">
                <p class="small texto-suave">Porcentaje esperado de cada grupo alimentario en el plato.</p>
                <style>
                    .grupo-reglas { border: 1px solid var(--nd-outline-variant, #ccc); border-radius: 12px; margin-bottom: .6rem; overflow: hidden; }
                    .grupo-reglas-cabecera { width: 100%; display: flex; align-items: center; gap: .5rem; padding: .6rem .75rem; background: var(--nd-surface-container-low, #f6f6f6); border: 0; text-align: left; }
                    .grupo-reglas-cabecera .bi-chevron-right { transition: transform .15s; }
                    .grupo-reglas.abierto .grupo-reglas-cabecera .bi-chevron-right { transform: rotate(90deg); }
                    .grupo-reglas-resumen { font-size: .8rem; white-space: nowrap; overflow: hidden; text-overflow: ellipsis; }
                    .grupo-reglas-cuerpo { padding: .5rem .75rem .75rem; }
                    .tabla-reglas { min-width: 640px; margin-bottom: .25rem; }
                    .tabla-reglas th { font-size: .75rem; font-weight: 600; white-space: nowrap; }
                    .tabla-reglas td { vertical-align: middle; }
                    .tabla-reglas .col-numero { width: 90px; }
                </style>
                <div id="listaReglas"></div>
                <button type="button" class="btn btn-outline-primary btn-sm" id="btnAgregarRegla"><i class="bi bi-plus-lg me-1"></i>Agregar regla</button>
                <div class="fila-editor mt-3">
                    <span class="etiqueta-seccion d-block mb-2">Copiar reglas entre comidas</span>
                    <div class="row g-2 align-items-end">
                        <div class="col-6 col-md-4"><label class="form-label" for="ddlCopiarDesde">Desde</label><select class="form-select" id="ddlCopiarDesde"></select></div>
                        <div class="col-6 col-md-4"><label class="form-label" for="ddlCopiarHacia">Hacia</label><select class="form-select" id="ddlCopiarHacia"></select></div>
                        <div class="col-12 col-md-4"><button type="button" class="btn btn-outline-primary w-100" id="btnCopiarReglas"><i class="bi bi-copy me-1"></i>Copiar reglas</button></div>
                    </div>
                    <div class="small texto-suave mt-2" id="msgCopiarReglas"></div>
                </div>
                <asp:HiddenField ID="hfReglas" runat="server" Value="[]" />
            </div>

            <div class="tab-pane fade" id="paneRestricciones" role="tabpanel">
                <p class="small texto-suave">Alimentos, preparaciones, horarios o frecuencias que el plan limita.</p>
                <div id="listaRestricciones"></div>
                <button type="button" class="btn btn-outline-primary btn-sm" id="btnAgregarRestriccion"><i class="bi bi-plus-lg me-1"></i>Agregar restricción</button>
                <asp:HiddenField ID="hfRestricciones" runat="server" Value="[]" />
            </div>

        </div>

        <div class="d-flex justify-content-end gap-2 mt-3">
            <a class="btn btn-outline-secondary" href="<%: ResolveUrl("~/Dieta.aspx") %>">Cancelar</a>
            <asp:Button ID="btnGuardar" runat="server" CssClass="btn btn-primary" Text="Guardar dieta" OnClick="btnGuardar_Click" />
        </div>
    </section>

</asp:Content>

<asp:Content ID="scripts" ContentPlaceHolderID="cphScripts" runat="server">
    <script type="text/javascript">
        var ndDatos = <asp:Literal ID="litDatosJs" runat="server" />;

        (function () {
            var protocolos = leer('<%= hfProtocolos.ClientID %>');
            var reglas = leer('<%= hfReglas.ClientID %>');
            var restricciones = leer('<%= hfRestricciones.ClientID %>');
            var temporizadores = {};

            function leer(id) {
                var campo = document.getElementById(id);

                try {
                    return JSON.parse(campo.value || '[]');
                } catch (e) {
                    return [];
                }
            }

            function guardar() {
                document.getElementById('<%= hfProtocolos.ClientID %>').value = JSON.stringify(protocolos);
                document.getElementById('<%= hfReglas.ClientID %>').value = JSON.stringify(reglas);
                document.getElementById('<%= hfRestricciones.ClientID %>').value = JSON.stringify(restricciones);
            }

            function escapar(valor) {
                if (valor === null || valor === undefined) {
                    return '';
                }
                return String(valor).replace(/&/g, '&amp;').replace(/"/g, '&quot;').replace(/</g, '&lt;').replace(/>/g, '&gt;');
            }

            function opciones(lista, seleccionado, vacio) {
                var html = '';

                if (vacio) {
                    html += '<option value="0">' + vacio + '</option>';
                }

                for (var i = 0; i < lista.length; i++) {
                    html += '<option value="' + lista[i].valor + '"' + (String(lista[i].valor) === String(seleccionado) ? ' selected' : '') + '>' + lista[i].texto + '</option>';
                }

                return html;
            }

            /* -------------------- Protocolos -------------------- */

            function renderProtocolos() {
                var contenedor = document.getElementById('listaProtocolos');

                if (!protocolos.length) {
                    contenedor.innerHTML = '<p class="texto-suave small">Sin protocolos cargados.</p>';
                    return;
                }

                var html = '';

                for (var i = 0; i < protocolos.length; i++) {
                    var p = protocolos[i];
                    html += '<div class="fila-editor">';
                    html += '<div class="d-flex justify-content-between mb-2"><span class="etiqueta-seccion">Protocolo ' + (i + 1) + '</span>';
                    html += '<button type="button" class="btn btn-sm btn-link text-danger p-0" data-quitar-protocolo="' + i + '"><i class="bi bi-trash"></i></button></div>';
                    html += '<div class="row g-2">';
                    html += '<div class="col-12 col-md-5"><label class="form-label">Tipo</label><select class="form-select" data-proto="' + i + '" data-campo="tipo">' + opciones(ndDatos.tiposProtocolo, p.tipo) + '</select></div>';
                    html += '<div class="col-12 col-md-7"><label class="form-label">Nombre</label><input type="text" class="form-control" data-proto="' + i + '" data-campo="nombre" maxlength="100" value="' + escapar(p.nombre) + '" /></div>';

                    if (Number(p.tipo) === 2) {
                        html += '<div class="col-6"><label class="form-label">Ventana desde</label><input type="time" class="form-control" data-proto="' + i + '" data-campo="ventanaInicio" value="' + escapar(p.ventanaInicio) + '" /></div>';
                        html += '<div class="col-6"><label class="form-label">Ventana hasta</label><input type="time" class="form-control" data-proto="' + i + '" data-campo="ventanaFin" value="' + escapar(p.ventanaFin) + '" /></div>';
                        html += '<div class="col-12"><div class="small texto-suave" id="duracion-' + i + '"></div></div>';
                    }

                    if (Number(p.tipo) === 1) {
                        html += '<div class="col-12"><label class="form-label">Horarios de comida</label><div>';

                        var horarios = p.horarios || [];

                        for (var h = 0; h < horarios.length; h++) {
                            html += '<div class="d-flex gap-2 align-items-end mb-2">';
                            html += '<div class="flex-grow-1"><select class="form-select form-select-sm" data-proto="' + i + '" data-horario="' + h + '" data-campo="tipoComida">' + opciones(ndDatos.tiposComida, horarios[h].tipoComida) + '</select></div>';
                            html += '<div><input type="time" class="form-control form-control-sm" data-proto="' + i + '" data-horario="' + h + '" data-campo="hora" value="' + escapar(horarios[h].hora) + '" /></div>';
                            html += '<div style="width:110px"><input type="number" class="form-control form-control-sm" data-proto="' + i + '" data-horario="' + h + '" data-campo="tolerancia" min="0" value="' + (horarios[h].tolerancia || 0) + '" title="Tolerancia en minutos" /></div>';
                            html += '<button type="button" class="btn btn-sm btn-link text-danger p-0" data-quitar-horario="' + i + '" data-horario="' + h + '"><i class="bi bi-x-lg"></i></button>';
                            html += '</div>';
                        }

                        html += '</div><button type="button" class="btn btn-sm btn-outline-primary" data-agregar-horario="' + i + '"><i class="bi bi-plus-lg me-1"></i>Agregar horario</button></div>';
                    }

                    html += '</div></div>';
                }

                contenedor.innerHTML = html;

                for (var j = 0; j < protocolos.length; j++) {
                    actualizarDuracion(j);
                }
            }

            function actualizarDuracion(indice) {
                var etiqueta = document.getElementById('duracion-' + indice);

                if (!etiqueta) {
                    return;
                }

                var p = protocolos[indice];
                var desde = p.ventanaInicio;
                var hasta = p.ventanaFin;

                if (!desde || !hasta) {
                    etiqueta.textContent = '';
                    return;
                }

                var minutos = calcularMinutos(desde, hasta);

                if (minutos <= 0) {
                    etiqueta.textContent = 'Revisá la ventana: las horas deben ser distintas.';
                    return;
                }

                etiqueta.textContent = 'Ventana de ' + (minutos / 60).toFixed(1).replace('.', ',') + ' h · ayuno de ' + (24 - minutos / 60).toFixed(1).replace('.', ',') + ' h';
            }

            function calcularMinutos(desde, hasta) {
                var a = aMinutos(desde);
                var b = aMinutos(hasta);

                if (a < 0 || b < 0) {
                    return 0;
                }

                var diferencia = b - a;

                if (diferencia < 0) {
                    diferencia += 24 * 60;
                }

                return diferencia;
            }

            function aMinutos(hora) {
                if (!hora) {
                    return -1;
                }

                var partes = hora.split(':');

                if (partes.length < 2) {
                    return -1;
                }

                return parseInt(partes[0], 10) * 60 + parseInt(partes[1], 10);
            }

            document.getElementById('btnAgregarProtocolo').addEventListener('click', function () {
                protocolos.push({ tipo: 2, nombre: 'Ayuno intermitente', ventanaInicio: '12:00', ventanaFin: '20:00', horarios: [] });
                renderProtocolos();
            });

            /* -------------------- Reglas -------------------- */

            function nombreTipoComida(valor) {
                if (!valor) {
                    return 'Todas las comidas';
                }

                for (var i = 0; i < ndDatos.tiposComida.length; i++) {
                    if (String(ndDatos.tiposComida[i].valor) === String(valor)) {
                        return ndDatos.tiposComida[i].texto;
                    }
                }

                return 'Comida';
            }

            function ordenTiposComida() {
                var orden = [0];

                for (var i = 0; i < ndDatos.tiposComida.length; i++) {
                    orden.push(parseInt(ndDatos.tiposComida[i].valor, 10));
                }

                return orden;
            }

            // Grupos de reglas desplegados (por tipo de comida). Arrancan cerrados.
            var gruposAbiertos = {};

            function nombreGrupoAlimentario(valor) {
                for (var i = 0; i < ndDatos.grupos.length; i++) {
                    if (String(ndDatos.grupos[i].valor) === String(valor)) {
                        return ndDatos.grupos[i].texto;
                    }
                }

                return '';
            }

            function renderReglas() {
                var contenedor = document.getElementById('listaReglas');

                if (!reglas.length) {
                    contenedor.innerHTML = '<p class="texto-suave small">Sin reglas de composición cargadas.</p>';
                    return;
                }

                var html = '';
                var orden = ordenTiposComida();

                // Cada tipo de comida es un bloque desplegable; adentro, una fila por
                // regla con todos sus campos en horizontal. "i" sigue siendo la
                // posicion en el arreglo original para que la edicion funcione igual.
                for (var g = 0; g < orden.length; g++) {
                    var tipo = orden[g];
                    var indices = [];

                    for (var k = 0; k < reglas.length; k++) {
                        if ((parseInt(reglas[k].tipoComida, 10) || 0) === tipo) {
                            indices.push(k);
                        }
                    }

                    if (!indices.length) {
                        continue;
                    }

                    var nombre = nombreTipoComida(tipo);
                    var abierto = !!gruposAbiertos[tipo];
                    var resumen = [];

                    for (var m = 0; m < indices.length; m++) {
                        resumen.push(nombreGrupoAlimentario(reglas[indices[m]].grupo) + ' ' + (reglas[indices[m]].porcentajeObjetivo || 0) + ' %');
                    }

                    html += '<div class="grupo-reglas' + (abierto ? ' abierto' : '') + '">';
                    html += '<button type="button" class="grupo-reglas-cabecera" data-alternar-grupo="' + tipo + '" aria-expanded="' + abierto + '">';
                    html += '<i class="bi bi-chevron-right"></i>';
                    html += '<strong>' + escapar(nombre) + '</strong>';
                    html += '<span class="badge rounded-pill text-bg-secondary">' + indices.length + (indices.length === 1 ? ' regla' : ' reglas') + '</span>';
                    html += '<span class="grupo-reglas-resumen texto-suave flex-grow-1">' + escapar(resumen.join(' · ')) + '</span>';
                    html += '</button>';

                    if (abierto) {
                        html += '<div class="grupo-reglas-cuerpo"><div class="table-responsive"><table class="table table-sm tabla-reglas">';
                        html += '<thead><tr><th>Regla</th><th>Comida</th><th>Grupo</th><th>Objetivo %</th><th>Tolerancia %</th><th>Medición</th><th></th></tr></thead><tbody>';

                        for (var n = 0; n < indices.length; n++) {
                            var i = indices[n];
                            var r = reglas[i];
                            var etiqueta = tipo === 0 ? 'General ' + (n + 1) : nombre + ' ' + (n + 1);
                            html += '<tr>';
                            html += '<td class="etiqueta-seccion text-nowrap">' + escapar(etiqueta) + '</td>';
                            html += '<td><select class="form-select form-select-sm" aria-label="Comida" data-regla="' + i + '" data-campo="tipoComida">' + opciones(ndDatos.tiposComida, r.tipoComida, 'Todas') + '</select></td>';
                            html += '<td><select class="form-select form-select-sm" aria-label="Grupo" data-regla="' + i + '" data-campo="grupo">' + opciones(ndDatos.grupos, r.grupo) + '</select></td>';
                            html += '<td class="col-numero"><input type="number" class="form-control form-control-sm" aria-label="Objetivo %" min="0" max="100" step="1" data-regla="' + i + '" data-campo="porcentajeObjetivo" value="' + (r.porcentajeObjetivo || 0) + '" /></td>';
                            html += '<td class="col-numero"><input type="number" class="form-control form-control-sm" aria-label="Tolerancia %" min="0" max="100" step="1" data-regla="' + i + '" data-campo="toleranciaPorcentual" value="' + (r.toleranciaPorcentual || 0) + '" /></td>';
                            html += '<td><select class="form-select form-select-sm" aria-label="Medición" data-regla="' + i + '" data-campo="modo">' + opciones(ndDatos.modos, r.modo) + '</select></td>';
                            html += '<td class="text-end"><button type="button" class="btn btn-sm btn-link text-danger p-0" title="Quitar regla" data-quitar-regla="' + i + '"><i class="bi bi-trash"></i></button></td>';
                            html += '</tr>';
                        }

                        html += '</tbody></table></div>';
                        html += '<button type="button" class="btn btn-sm btn-link p-0" data-agregar-regla="' + tipo + '"><i class="bi bi-plus-lg me-1"></i>Agregar a ' + escapar(nombre) + '</button>';
                        html += '</div>';
                    }

                    html += '</div>';
                }

                contenedor.innerHTML = html;
            }

            document.getElementById('listaReglas').addEventListener('click', function (e) {
                var alternar = e.target.closest('[data-alternar-grupo]');

                if (alternar) {
                    var tipoGrupo = parseInt(alternar.getAttribute('data-alternar-grupo'), 10) || 0;
                    gruposAbiertos[tipoGrupo] = !gruposAbiertos[tipoGrupo];
                    renderReglas();
                    return;
                }

                var boton = e.target.closest('[data-agregar-regla]');

                if (!boton) {
                    return;
                }

                var tipoNuevo = parseInt(boton.getAttribute('data-agregar-regla'), 10) || 0;
                reglas.push({ tipoComida: tipoNuevo, grupo: 1, porcentajeObjetivo: 50, toleranciaPorcentual: 10, modo: 1 });
                gruposAbiertos[tipoNuevo] = true;
                renderReglas();
            });

            // Copiar reglas de una comida a otra: reemplaza las reglas del destino
            // (previa confirmacion) por copias de las del origen.
            (function () {
                var desde = document.getElementById('ddlCopiarDesde');
                var hacia = document.getElementById('ddlCopiarHacia');
                var mensaje = document.getElementById('msgCopiarReglas');

                desde.innerHTML = opciones(ndDatos.tiposComida, 2, 'Todas las comidas');
                hacia.innerHTML = opciones(ndDatos.tiposComida, 4);

                document.getElementById('btnCopiarReglas').addEventListener('click', function () {
                    var origen = parseInt(desde.value, 10) || 0;
                    var destino = parseInt(hacia.value, 10) || 0;

                    if (origen === destino) {
                        mensaje.textContent = 'Elegí comidas distintas para copiar.';
                        return;
                    }

                    var copias = [];
                    var existentes = 0;

                    for (var i = 0; i < reglas.length; i++) {
                        var tipo = parseInt(reglas[i].tipoComida, 10) || 0;

                        if (tipo === origen) {
                            copias.push({ tipoComida: destino, grupo: reglas[i].grupo, porcentajeObjetivo: reglas[i].porcentajeObjetivo, toleranciaPorcentual: reglas[i].toleranciaPorcentual, modo: reglas[i].modo });
                        } else if (tipo === destino) {
                            existentes++;
                        }
                    }

                    if (!copias.length) {
                        mensaje.textContent = nombreTipoComida(origen) + ' no tiene reglas para copiar.';
                        return;
                    }

                    if (existentes > 0 && !confirm(nombreTipoComida(destino) + ' ya tiene ' + existentes + ' regla(s). ¿Reemplazarlas por las de ' + nombreTipoComida(origen) + '?')) {
                        return;
                    }

                    reglas = reglas.filter(function (r) { return (parseInt(r.tipoComida, 10) || 0) !== destino; }).concat(copias);
                    gruposAbiertos[destino] = true;
                    renderReglas();
                    mensaje.textContent = 'Se copiaron ' + copias.length + ' regla(s) de ' + nombreTipoComida(origen) + ' a ' + nombreTipoComida(destino) + '. Recordá guardar la dieta.';
                });
            })();

            document.getElementById('btnAgregarRegla').addEventListener('click', function () {
                reglas.push({ tipoComida: 0, grupo: 1, porcentajeObjetivo: 50, toleranciaPorcentual: 10, modo: 1 });
                gruposAbiertos[0] = true;
                renderReglas();
            });

            /* -------------------- Restricciones -------------------- */

            // Grupos de restricciones desplegados (por grupo alimentario). Arrancan cerrados.
            var gruposRestriccionAbiertos = {};

            // Grupo alimentario en el que se muestra una restriccion: el grupo de la
            // restriccion o, si eligio un alimento, el grupo de ese alimento.
            // 0 = sin grupo (horarios, preparaciones sin grupo, etc.).
            function grupoDeRestriccion(x) {
                var grupo = parseInt(x.grupo, 10) || 0;

                if (grupo) {
                    return grupo;
                }

                if (x.alimentoId && x.alimentoGrupo) {
                    return parseInt(x.alimentoGrupo, 10) || 0;
                }

                return 0;
            }

            function nombreGrupoRestriccion(grupo) {
                return grupo ? nombreGrupoAlimentario(grupo) : 'Sin grupo alimentario';
            }

            function renderRestricciones() {
                var contenedor = document.getElementById('listaRestricciones');

                if (!restricciones.length) {
                    contenedor.innerHTML = '<p class="texto-suave small">Sin restricciones cargadas.</p>';
                    return;
                }

                var html = '';
                var orden = [];

                for (var o = 0; o < ndDatos.grupos.length; o++) {
                    orden.push(parseInt(ndDatos.grupos[o].valor, 10));
                }

                orden.push(0);

                for (var g = 0; g < orden.length; g++) {
                    var clave = orden[g];
                    var indices = [];

                    for (var k = 0; k < restricciones.length; k++) {
                        if (grupoDeRestriccion(restricciones[k]) === clave) {
                            indices.push(k);
                        }
                    }

                    if (!indices.length) {
                        continue;
                    }

                    var nombre = nombreGrupoRestriccion(clave);
                    var abierto = !!gruposRestriccionAbiertos[clave];
                    var resumen = [];

                    for (var m = 0; m < indices.length; m++) {
                        var xr = restricciones[indices[m]];
                        resumen.push(xr.descripcion || xr.alimentoNombre || nombreTipoRestriccion(xr.tipo));
                    }

                    html += '<div class="grupo-reglas' + (abierto ? ' abierto' : '') + '">';
                    html += '<button type="button" class="grupo-reglas-cabecera" data-alternar-grupo-restriccion="' + clave + '" aria-expanded="' + abierto + '">';
                    html += '<i class="bi bi-chevron-right"></i>';
                    html += '<strong>' + escapar(nombre) + '</strong>';
                    html += '<span class="badge rounded-pill text-bg-secondary">' + indices.length + (indices.length === 1 ? ' restricción' : ' restricciones') + '</span>';
                    html += '<span class="grupo-reglas-resumen texto-suave flex-grow-1">' + escapar(resumen.join(' · ')) + '</span>';
                    html += '</button>';

                    if (abierto) {
                        html += '<div class="grupo-reglas-cuerpo">';

                        for (var n = 0; n < indices.length; n++) {
                            var i = indices[n];
                            var x = restricciones[i];
                            var tipo = Number(x.tipo);
                            var etiqueta = 'Restricción ' + nombre + ' ' + (n + 1);
                            html += '<div class="fila-editor">';
                            html += '<div class="d-flex justify-content-between mb-2"><span class="etiqueta-seccion">' + escapar(etiqueta) + '</span>';
                            html += '<button type="button" class="btn btn-sm btn-link text-danger p-0" title="Quitar restricción" data-quitar-restriccion="' + i + '"><i class="bi bi-trash"></i></button></div>';
                            html += '<div class="row g-2">';
                            html += '<div class="col-12 col-md-4"><label class="form-label">Tipo</label><select class="form-select" data-restriccion="' + i + '" data-campo="tipo">' + opciones(ndDatos.tiposRestriccion, tipo) + '</select></div>';
                            html += '<div class="col-12 col-md-8"><label class="form-label">Descripción</label><input type="text" class="form-control" maxlength="250" data-restriccion="' + i + '" data-campo="descripcion" value="' + escapar(x.descripcion) + '" /></div>';

                            if (tipo === 1 || tipo === 2 || tipo === 5) {
                                html += '<div class="col-12 col-md-6"><label class="form-label">Alimento</label><input type="text" class="form-control" list="sug-r' + i + '" data-restriccion="' + i + '" data-campo="alimentoNombre" value="' + escapar(x.alimentoNombre) + '" placeholder="Buscar en el catálogo" /><datalist id="sug-r' + i + '"></datalist></div>';
                                html += '<div class="col-6 col-md-3"><label class="form-label">... o grupo</label><select class="form-select" data-restriccion="' + i + '" data-campo="grupo">' + opciones(ndDatos.grupos, x.grupo, 'Ninguno') + '</select></div>';
                            }

                            if (tipo === 5) {
                                html += '<div class="col-6 col-md-3"><label class="form-label">Máximo por semana</label><input type="number" class="form-control" min="1" data-restriccion="' + i + '" data-campo="maximoPorSemana" value="' + (x.maximoPorSemana || '') + '" /></div>';
                            }

                            if (tipo === 3) {
                                html += '<div class="col-12 col-md-4"><label class="form-label">Preparación no permitida</label><select class="form-select" data-restriccion="' + i + '" data-campo="preparacion">' + opciones(ndDatos.preparaciones, x.preparacion) + '</select></div>';
                                html += '<div class="col-12 col-md-4"><label class="form-label">Grupo (opcional)</label><select class="form-select" data-restriccion="' + i + '" data-campo="grupo">' + opciones(ndDatos.grupos, x.grupo, 'Ninguno') + '</select></div>';
                            }

                            if (tipo === 4) {
                                html += '<div class="col-6 col-md-3"><label class="form-label">Desde</label><input type="time" class="form-control" data-restriccion="' + i + '" data-campo="horaDesde" value="' + escapar(x.horaDesde) + '" /></div>';
                                html += '<div class="col-6 col-md-3"><label class="form-label">Hasta</label><input type="time" class="form-control" data-restriccion="' + i + '" data-campo="horaHasta" value="' + escapar(x.horaHasta) + '" /></div>';
                            }

                            html += '<div class="col-12 col-md-6"><label class="form-label">Aplica a la comida (opcional)</label><select class="form-select" data-restriccion="' + i + '" data-campo="tipoComida">' + opciones(ndDatos.tiposComida, x.tipoComida, 'Todas') + '</select></div>';
                            html += '</div></div>';
                        }

                        if (clave) {
                            html += '<button type="button" class="btn btn-sm btn-link p-0" data-agregar-restriccion="' + clave + '"><i class="bi bi-plus-lg me-1"></i>Agregar restricción de ' + escapar(nombre) + '</button>';
                        }

                        html += '</div>';
                    }

                    html += '</div>';
                }

                contenedor.innerHTML = html;
            }

            function nombreTipoRestriccion(valor) {
                for (var i = 0; i < ndDatos.tiposRestriccion.length; i++) {
                    if (String(ndDatos.tiposRestriccion[i].valor) === String(valor)) {
                        return ndDatos.tiposRestriccion[i].texto;
                    }
                }

                return 'Restricción';
            }

            document.getElementById('listaRestricciones').addEventListener('click', function (e) {
                var alternar = e.target.closest('[data-alternar-grupo-restriccion]');

                if (alternar) {
                    var clave = parseInt(alternar.getAttribute('data-alternar-grupo-restriccion'), 10) || 0;
                    gruposRestriccionAbiertos[clave] = !gruposRestriccionAbiertos[clave];
                    renderRestricciones();
                    return;
                }

                var agregar = e.target.closest('[data-agregar-restriccion]');

                if (agregar) {
                    var grupoNuevo = parseInt(agregar.getAttribute('data-agregar-restriccion'), 10) || 0;
                    restricciones.push({ tipo: 1, descripcion: '', alimentoId: null, alimentoNombre: '', alimentoGrupo: null, grupo: grupoNuevo, preparacion: 0, tipoComida: 0, horaDesde: '', horaHasta: '', maximoPorSemana: null });
                    gruposRestriccionAbiertos[grupoNuevo] = true;
                    renderRestricciones();
                }
            });

            document.getElementById('btnAgregarRestriccion').addEventListener('click', function () {
                restricciones.push({ tipo: 1, descripcion: '', alimentoId: null, alimentoNombre: '', alimentoGrupo: null, grupo: 0, preparacion: 0, tipoComida: 0, horaDesde: '', horaHasta: '', maximoPorSemana: null });
                gruposRestriccionAbiertos[0] = true;
                renderRestricciones();
            });

            /* -------------------- Eventos -------------------- */

            document.addEventListener('input', function (e) {
                var t = e.target;

                if (t.hasAttribute('data-proto')) {
                    actualizarProtocolo(t);
                } else if (t.hasAttribute('data-regla')) {
                    actualizarRegla(t);
                } else if (t.hasAttribute('data-restriccion')) {
                    actualizarRestriccion(t);
                }
            });

            document.addEventListener('change', function (e) {
                var t = e.target;

                if (t.hasAttribute('data-proto')) {
                    actualizarProtocolo(t);

                    var proto = parseInt(t.getAttribute('data-proto'), 10);

                    if (t.getAttribute('data-campo') === 'tipo') {
                        renderProtocolos();
                    } else if (t.getAttribute('data-campo') === 'ventanaInicio' || t.getAttribute('data-campo') === 'ventanaFin') {
                        actualizarDuracion(proto);
                    }
                } else if (t.hasAttribute('data-regla')) {
                    actualizarRegla(t);

                    if (t.getAttribute('data-campo') === 'tipoComida') {
                        gruposAbiertos[parseInt(t.value, 10) || 0] = true;
                        renderReglas();
                    }
                } else if (t.hasAttribute('data-restriccion')) {
                    actualizarRestriccion(t);

                    if (t.getAttribute('data-campo') === 'tipo') {
                        renderRestricciones();
                    }

                    if (t.getAttribute('data-campo') === 'grupo') {
                        var restriccionGrupo = restricciones[parseInt(t.getAttribute('data-restriccion'), 10)];

                        if (restriccionGrupo) {
                            gruposRestriccionAbiertos[grupoDeRestriccion(restriccionGrupo)] = true;
                        }

                        renderRestricciones();
                    }

                    if (t.getAttribute('data-campo') === 'alimentoNombre') {
                        completarRestriccion(t);
                    }
                }
            });

            function actualizarProtocolo(t) {
                var indice = parseInt(t.getAttribute('data-proto'), 10);
                var campo = t.getAttribute('data-campo');
                var horario = t.getAttribute('data-horario');

                if (isNaN(indice) || !protocolos[indice] || !campo) {
                    return;
                }

                if (horario !== null && horario !== undefined) {
                    var h = parseInt(horario, 10);

                    if (!protocolos[indice].horarios || !protocolos[indice].horarios[h]) {
                        return;
                    }

                    if (campo === 'hora') {
                        protocolos[indice].horarios[h].hora = t.value;
                    } else {
                        protocolos[indice].horarios[h][campo] = parseInt(t.value, 10) || 0;
                    }

                    return;
                }

                if (campo === 'tipo') {
                    protocolos[indice].tipo = parseInt(t.value, 10) || 0;
                } else {
                    protocolos[indice][campo] = t.value;
                }
            }

            function actualizarRegla(t) {
                var indice = parseInt(t.getAttribute('data-regla'), 10);
                var campo = t.getAttribute('data-campo');

                if (isNaN(indice) || !reglas[indice] || !campo) {
                    return;
                }

                if (campo === 'porcentajeObjetivo' || campo === 'toleranciaPorcentual') {
                    reglas[indice][campo] = parseFloat(t.value) || 0;
                } else if (campo === 'tipoComida' || campo === 'grupo' || campo === 'modo') {
                    reglas[indice][campo] = parseInt(t.value, 10) || 0;
                } else {
                    reglas[indice][campo] = t.value;
                }
            }

            function actualizarRestriccion(t) {
                var indice = parseInt(t.getAttribute('data-restriccion'), 10);
                var campo = t.getAttribute('data-campo');

                if (isNaN(indice) || !restricciones[indice] || !campo) {
                    return;
                }

                if (campo === 'tipo' || campo === 'grupo' || campo === 'preparacion' || campo === 'tipoComida' || campo === 'maximoPorSemana') {
                    var numero = parseInt(t.value, 10);
                    restricciones[indice][campo] = isNaN(numero) ? 0 : numero;
                } else {
                    restricciones[indice][campo] = t.value;
                }
            }

            function completarRestriccion(t) {
                var indice = parseInt(t.getAttribute('data-restriccion'), 10);
                var lista = document.getElementById('sug-r' + indice);

                if (!lista || !restricciones[indice]) {
                    return;
                }

                // Si el nombre cambio, el alimento elegido antes ya no vale.
                restricciones[indice].alimentoId = null;
                restricciones[indice].alimentoGrupo = null;

                var opcionesLista = lista.getElementsByTagName('option');

                for (var i = 0; i < opcionesLista.length; i++) {
                    if (opcionesLista[i].value.toLowerCase() === (t.value || '').toLowerCase()) {
                        restricciones[indice].alimentoId = parseInt(opcionesLista[i].getAttribute('data-id'), 10);
                        // El grupo del alimento solo se usa para ubicarla en pantalla; no se
                        // copia al grupo de la restriccion, porque eso restringiria todo el grupo.
                        restricciones[indice].alimentoGrupo = parseInt(opcionesLista[i].getAttribute('data-grupo'), 10) || null;
                        gruposRestriccionAbiertos[grupoDeRestriccion(restricciones[indice])] = true;
                        renderRestricciones();
                        return;
                    }
                }
            }

            document.addEventListener('click', function (e) {
                var quitarProtocolo = e.target.closest('[data-quitar-protocolo]');
                var agregarHorario = e.target.closest('[data-agregar-horario]');
                var quitarHorario = e.target.closest('[data-quitar-horario]');
                var quitarRegla = e.target.closest('[data-quitar-regla]');
                var quitarRestriccion = e.target.closest('[data-quitar-restriccion]');

                if (quitarProtocolo) {
                    protocolos.splice(parseInt(quitarProtocolo.getAttribute('data-quitar-protocolo'), 10), 1);
                    renderProtocolos();
                    return;
                }

                if (agregarHorario) {
                    var i = parseInt(agregarHorario.getAttribute('data-agregar-horario'), 10);

                    if (protocolos[i]) {
                        protocolos[i].horarios = protocolos[i].horarios || [];
                        protocolos[i].horarios.push({ tipoComida: 1, hora: '12:00', tolerancia: 30 });
                        renderProtocolos();
                    }

                    return;
                }

                if (quitarHorario) {
                    var ip = parseInt(quitarHorario.getAttribute('data-quitar-horario'), 10);
                    var h = parseInt(quitarHorario.getAttribute('data-horario'), 10);

                    if (protocolos[ip] && protocolos[ip].horarios) {
                        protocolos[ip].horarios.splice(h, 1);
                        renderProtocolos();
                    }

                    return;
                }

                if (quitarRegla) {
                    reglas.splice(parseInt(quitarRegla.getAttribute('data-quitar-regla'), 10), 1);
                    renderReglas();
                    return;
                }

                if (quitarRestriccion) {
                    restricciones.splice(parseInt(quitarRestriccion.getAttribute('data-quitar-restriccion'), 10), 1);
                    renderRestricciones();
                }
            });

            /* Sugerencias de alimentos para restricciones */
            document.addEventListener('input', function (e) {
                var t = e.target;

                if (t.getAttribute('data-campo') !== 'alimentoNombre' || !t.hasAttribute('data-restriccion')) {
                    return;
                }

                var indice = parseInt(t.getAttribute('data-restriccion'), 10);
                var texto = t.value;

                if (temporizadores[indice]) {
                    clearTimeout(temporizadores[indice]);
                }

                if (!texto || texto.length < 2) {
                    return;
                }

                temporizadores[indice] = setTimeout(function () {
                    fetch('Sugerencias.ashx?q=' + encodeURIComponent(texto))
                        .then(function (r) { return r.json(); })
                        .then(function (datos) {
                            var lista = document.getElementById('sug-r' + indice);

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
            });

            document.addEventListener('submit', function () {
                guardar();
            });

            renderProtocolos();
            renderReglas();
            renderRestricciones();
        })();
    </script>
</asp:Content>
