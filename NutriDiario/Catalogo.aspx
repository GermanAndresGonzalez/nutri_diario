<%@ Page Title="Catálogo de alimentos — NutriDiario" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Catalogo.aspx.cs" Inherits="NutriDiario.PaginaCatalogo" %>

<asp:Content ID="titulo" ContentPlaceHolderID="cphTitulo" runat="server">Catálogo de alimentos — NutriDiario</asp:Content>

<asp:Content ID="cuerpo" ContentPlaceHolderID="cphContenido" runat="server">

    <div class="mb-3">
        <h1 class="h4 mb-0">Catálogo de alimentos</h1>
        <p class="texto-suave small mb-0">Clasificá tus alimentos habituales según tu plan.</p>
    </div>

    <section class="card p-3 mb-3">
        <div class="row g-2 align-items-end">
            <div class="col-12 col-md-6">
                <label class="form-label" for="<%= txtBuscar.ClientID %>">Buscar alimento</label>
                <asp:TextBox ID="txtBuscar" runat="server" CssClass="form-control" MaxLength="100" placeholder="Ej.: quinoa" />
            </div>
            <div class="col-6 col-md-3">
                <asp:Button ID="btnBuscar" runat="server" CssClass="btn btn-primary w-100" Text="Buscar" OnClick="btnBuscar_Click" />
            </div>
            <div class="col-6 col-md-3">
                <asp:Button ID="btnLimpiar" runat="server" CssClass="btn btn-outline-secondary w-100" Text="Limpiar" OnClick="btnLimpiar_Click" CausesValidation="false" />
            </div>
        </div>
    </section>

    <div class="d-flex justify-content-between align-items-center mb-2">
        <h2 class="h6 mb-0">Alimentos</h2>
        <span class="texto-suave small"><asp:Literal ID="litCantidad" runat="server" /></span>
    </div>

    <div class="card p-0 mb-4">
        <table class="table table-sm align-middle mb-0">
            <thead>
                <tr>
                    <th scope="col">Nombre</th>
                    <th scope="col">Grupo</th>
                    <th scope="col" class="text-end">Clasificación</th>
                </tr>
            </thead>
            <tbody>
                <asp:Repeater ID="rptAlimentos" runat="server">
                    <ItemTemplate>
                        <tr>
                            <td><%#: Eval("Nombre") %></td>
                            <td class="small texto-suave"><%#: Eval("GrupoTexto") %></td>
                            <td class="text-end"><%# Eval("ClasificacionHtml") %></td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
            </tbody>
        </table>
    </div>

    <asp:Panel ID="pnlSinResultados" runat="server" Visible="false" CssClass="card p-3 texto-suave small mb-4">
        No encontramos alimentos con ese nombre.
    </asp:Panel>

</asp:Content>
