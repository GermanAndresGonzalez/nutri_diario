<%@ Page Title="Peso y ejercicio — NutriDiario" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PesoEjercicio.aspx.cs" Inherits="NutriDiario.PaginaPesoEjercicio" %>

<asp:Content ID="titulo" ContentPlaceHolderID="cphTitulo" runat="server">Peso y ejercicio — NutriDiario</asp:Content>

<asp:Content ID="cuerpo" ContentPlaceHolderID="cphContenido" runat="server">

    <div class="mb-3">
        <h1 class="h4 mb-0">Peso y ejercicio</h1>
        <p class="texto-suave small mb-0">Registrá tu evolución corporal y tu actividad física.</p>
    </div>

    <section class="card p-3 mb-3">
        <h2 class="h6 mb-3">Peso</h2>
        <div class="row g-3">
            <div class="col-6 col-md-3">
                <label class="form-label" for="<%= txtFechaPeso.ClientID %>">Fecha</label>
                <asp:TextBox ID="txtFechaPeso" runat="server" TextMode="Date" CssClass="form-control" />
            </div>
            <div class="col-6 col-md-3">
                <label class="form-label" for="<%= txtPeso.ClientID %>">Peso (kg)</label>
                <asp:TextBox ID="txtPeso" runat="server" TextMode="Number" CssClass="form-control" step="0.1" min="20" max="400" />
            </div>
            <div class="col-12 col-md-6">
                <label class="form-label" for="<%= txtNota.ClientID %>">Nota <span class="texto-suave fw-normal">(opcional)</span></label>
                <asp:TextBox ID="txtNota" runat="server" CssClass="form-control" MaxLength="1000" placeholder="Ej.: en ayunas" />
            </div>
        </div>
        <div class="text-end mt-3">
            <asp:Button ID="btnRegistrarPeso" runat="server" CssClass="btn btn-primary" Text="Registrar peso" OnClick="btnRegistrarPeso_Click" />
        </div>

        <div class="divisor-suave"></div>

        <h3 class="h6 mb-2">Últimos registros</h3>
        <asp:Repeater ID="rptPesos" runat="server">
            <ItemTemplate>
                <div class="d-flex justify-content-between align-items-center small py-1 border-bottom">
                    <span class="texto-suave"><%#: Eval("FechaTexto") %></span>
                    <span class="mono"><%#: Eval("PesoTexto") %></span>
                    <span class="texto-suave text-truncate ms-2" style="max-width: 45%;"><%#: Eval("Nota") %></span>
                </div>
            </ItemTemplate>
        </asp:Repeater>
        <asp:Panel ID="pnlSinPesos" runat="server" Visible="false" CssClass="texto-suave small">Todavía no registraste tu peso.</asp:Panel>
    </section>

    <section class="card p-3 mb-4">
        <h2 class="h6 mb-3">Ejercicio</h2>
        <div class="row g-3">
            <div class="col-12 col-md-4">
                <label class="form-label" for="<%= ddlTipoEjercicio.ClientID %>">Tipo</label>
                <asp:DropDownList ID="ddlTipoEjercicio" runat="server" CssClass="form-select" />
            </div>
            <div class="col-6 col-md-4">
                <label class="form-label" for="<%= txtDuracion.ClientID %>">Duración (min)</label>
                <asp:TextBox ID="txtDuracion" runat="server" TextMode="Number" CssClass="form-control" min="1" max="600" />
            </div>
            <div class="col-6 col-md-4">
                <label class="form-label" for="<%= ddlIntensidad.ClientID %>">Intensidad</label>
                <asp:DropDownList ID="ddlIntensidad" runat="server" CssClass="form-select" />
            </div>
            <div class="col-12">
                <label class="form-label" for="<%= txtComentarioEjercicio.ClientID %>">Comentario <span class="texto-suave fw-normal">(opcional)</span></label>
                <asp:TextBox ID="txtComentarioEjercicio" runat="server" CssClass="form-control" MaxLength="1000" />
            </div>
        </div>
        <div class="text-end mt-3">
            <asp:Button ID="btnRegistrarEjercicio" runat="server" CssClass="btn btn-primary" Text="Registrar ejercicio" OnClick="btnRegistrarEjercicio_Click" />
        </div>

        <div class="divisor-suave"></div>

        <h3 class="h6 mb-2">Ejercicios recientes</h3>
        <asp:Repeater ID="rptEjercicios" runat="server" OnItemCommand="rptEjercicios_ItemCommand">
            <ItemTemplate>
                <div class="d-flex justify-content-between align-items-center small py-1 border-bottom gap-2">
                    <div>
                        <div class="fw-bold"><%#: Eval("TipoTexto") %> · <%#: Eval("DuracionTexto") %></div>
                        <div class="texto-suave"><%#: Eval("FechaTexto") %> · <%#: Eval("IntensidadTexto") %></div>
                        <div class="texto-suave fst-italic"><%#: Eval("Comentario") %></div>
                    </div>
                    <asp:LinkButton ID="btnEliminar" runat="server" CssClass="btn btn-sm btn-outline-danger" CommandName="Eliminar" CommandArgument='<%# Eval("Id") %>' OnClientClick="return confirm('¿Eliminar este ejercicio?');"><i class="bi bi-trash"></i></asp:LinkButton>
                </div>
            </ItemTemplate>
        </asp:Repeater>
        <asp:Panel ID="pnlSinEjercicios" runat="server" Visible="false" CssClass="texto-suave small">Todavía no registraste ejercicios.</asp:Panel>
    </section>

</asp:Content>
