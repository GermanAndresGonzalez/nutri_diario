<%@ Page Title="Hoy — NutriDiario" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="NutriDiario.PaginaHoy" %>
<%@ Import Namespace="NutriDiario.Negocio.Evaluacion" %>

<asp:Content ID="titulo" ContentPlaceHolderID="cphTitulo" runat="server">Hoy — NutriDiario</asp:Content>

<asp:Content ID="cuerpo" ContentPlaceHolderID="cphContenido" runat="server">

    <div class="d-flex justify-content-between align-items-start mb-3 gap-2">
        <div>
            <h1 class="h4 mb-0">Hoy</h1>
            <p class="texto-suave mb-0 small"><asp:Literal ID="litFecha" runat="server" /></p>
        </div>
        <div class="d-flex gap-1">
            <asp:HyperLink ID="lnkDiaAnterior" runat="server" CssClass="btn btn-outline-primary btn-sm" ToolTip="Día anterior">
                <i class="bi bi-chevron-left"></i><span class="visually-hidden">Día anterior</span>
            </asp:HyperLink>
            <asp:HyperLink ID="lnkDiaSiguiente" runat="server" CssClass="btn btn-outline-primary btn-sm" ToolTip="Día siguiente">
                <i class="bi bi-chevron-right"></i><span class="visually-hidden">Día siguiente</span>
            </asp:HyperLink>
        </div>
    </div>

    <asp:Panel ID="pnlSinDieta" runat="server" Visible="false" CssClass="card p-4 mb-3 text-center">
        <i class="bi bi-clipboard2-plus display-6 mb-2" style="color: var(--nd-tertiary);"></i>
        <h2 class="h6 mb-1">Sin dieta vigente</h2>
        <p class="texto-suave small mb-3">Cargá el plan que te indicó tu nutricionista para que podamos evaluar tus comidas.</p>
        <a class="btn btn-primary" href="<%: ResolveUrl("~/Dieta.aspx") %>"><i class="bi bi-plus-lg me-1"></i>Cargar mi dieta</a>
    </asp:Panel>

    <asp:Panel ID="pnlPlan" runat="server" Visible="false">

        <section class="card p-3 mb-3">
            <div class="d-flex justify-content-between align-items-start gap-2">
                <div>
                    <span class="chip mb-2"><i class="bi bi-check2-circle"></i>Plan activo</span>
                    <h2 class="h6 mb-0"><asp:Literal ID="litNombreDieta" runat="server" /></h2>
                    <p class="texto-suave small mb-0"><asp:Literal ID="litNutricionista" runat="server" /></p>
                </div>
                <a class="btn btn-outline-primary btn-sm" href="<%: ResolveUrl("~/Dieta.aspx") %>">Editar</a>
            </div>
            <p class="small mb-0 mt-2 texto-suave"><asp:Literal ID="litProtocolo" runat="server" /></p>
        </section>

        <asp:Panel ID="pnlAyuno" runat="server" Visible="false" CssClass="card p-3 mb-3">
            <div class="d-flex justify-content-between align-items-center mb-2">
                <span class="etiqueta-seccion">Ayuno</span>
                <asp:Literal ID="litSemaforoAyuno" runat="server" />
            </div>
            <div class="row g-2">
                <div class="col-6">
                    <div class="card-soft h-100">
                        <div class="small texto-suave">Ventana de alimentación</div>
                        <div class="mono fs-6"><asp:Literal ID="litVentanaAyuno" runat="server" /></div>
                    </div>
                </div>
                <div class="col-6">
                    <div class="card-soft h-100">
                        <div class="small texto-suave">Ayuno real / objetivo</div>
                        <div class="mono fs-6"><asp:Literal ID="litHorasAyuno" runat="server" /></div>
                    </div>
                </div>
            </div>
            <p class="small texto-suave mt-2 mb-0"><asp:Literal ID="litMensajeAyuno" runat="server" /></p>
        </asp:Panel>

        <section class="mb-3">
            <div class="d-flex justify-content-between align-items-center mb-2">
                <h2 class="h6 mb-0">Reglas de hoy</h2>
                <span class="texto-suave small">Composición sugerida del plato</span>
            </div>
            <asp:Literal ID="litReglas" runat="server" />
        </section>

    </asp:Panel>

        <section class="mb-3">
            <div class="d-flex justify-content-between align-items-center mb-2">
                <h2 class="h6 mb-0">Comidas registradas</h2>
                <span class="texto-suave small"><asp:Literal ID="litCantidadComidas" runat="server" /></span>
            </div>

            <asp:Repeater ID="rptComidas" runat="server" OnItemDataBound="rptComidas_ItemDataBound" OnItemCommand="rptComidas_ItemCommand">
                <ItemTemplate>
                    <article class="card p-3 mb-2">
                        <div class="d-flex justify-content-between align-items-start gap-2">
                            <div>
                                <div class="d-flex align-items-center gap-2 mb-1">
                                    <span class="mono small texto-suave"><%#: Eval("HoraTexto") %></span>
                                    <span class="fw-bold"><%#: Eval("TipoTexto") %></span>
                                </div>
                                <div class="small texto-suave"><%#: Eval("PorcionesTexto") %></div>
                            </div>
                            <div class="text-end"><%# Eval("Semaforo") %></div>
                        </div>

                        <ul class="lista-items small mt-2">
                            <asp:Repeater ID="rptItems" runat="server">
                                <ItemTemplate>
                                    <li><%#: Eval("Texto") %></li>
                                </ItemTemplate>
                            </asp:Repeater>
                        </ul>

                        <p class="small texto-suave mt-2 mb-1"><%#: Eval("Comentarios") %></p>

                        <div class="d-flex justify-content-between align-items-center mt-2">
                            <button class="btn btn-sm btn-link p-0 collapse-link" type="button" data-bs-toggle="collapse" data-bs-target='#detalle-<%# Eval("Id") %>' aria-expanded="false">
                                <i class="bi bi-list-check me-1"></i>Ver detalle de la evaluación
                            </button>
                            <asp:LinkButton ID="btnEliminar" runat="server" CssClass="btn btn-sm btn-outline-danger" CommandName="Eliminar" CommandArgument='<%# Eval("Id") %>' OnClientClick="return confirm('¿Eliminar esta comida? Se borra también su evaluación.');">
                                <i class="bi bi-trash me-1"></i>Eliminar
                            </asp:LinkButton>
                        </div>

                        <div class="collapse mt-2" id='detalle-<%# Eval("Id") %>'>
                            <asp:Repeater ID="rptDetalles" runat="server">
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
                            <asp:Literal ID="litSinDetalle" runat="server" />
                        </div>
                    </article>
                </ItemTemplate>
            </asp:Repeater>

            <asp:Panel ID="pnlSinComidas" runat="server" Visible="false" CssClass="card p-3 text-center texto-suave small">
                Todavía no registraste comidas este día.
            </asp:Panel>
        </section>

        <section class="card p-3 mb-3">
            <h2 class="h6 mb-2">Comentario del día</h2>
            <asp:TextBox ID="txtComentario" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" MaxLength="1000" placeholder="¿Cómo te fue hoy?"></asp:TextBox>
            <div class="text-end mt-2">
                <asp:Button ID="btnGuardarComentario" runat="server" CssClass="btn btn-primary btn-sm" Text="Guardar comentario" OnClick="btnGuardarComentario_Click" />
            </div>
        </section>

        <asp:Panel ID="pnlEjercicios" runat="server" Visible="false" CssClass="card p-3 mb-3">
            <div class="d-flex justify-content-between align-items-center mb-2">
                <h2 class="h6 mb-0">Ejercicio de hoy</h2>
                <a class="small" href="<%: ResolveUrl("~/PesoEjercicio.aspx") %>">Registrar</a>
            </div>
            <asp:Repeater ID="rptEjercicios" runat="server">
                <ItemTemplate>
                    <div class="d-flex justify-content-between small border-bottom py-1">
                        <span><i class="bi bi-activity me-1"></i><%#: Eval("TipoTexto") %></span>
                        <span class="mono"><%#: Eval("DuracionTexto") %></span>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </asp:Panel>

        <div class="d-grid mb-4">
            <a class="btn btn-primary btn-lg" href="<%: ResolveUrl("~/RegistrarComida.aspx") %>"><i class="bi bi-plus-lg me-1"></i>Registrar comida</a>
        </div>

</asp:Content>
