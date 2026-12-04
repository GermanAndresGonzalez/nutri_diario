<%@ Page Title="Diario — NutriDiario" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Diario.aspx.cs" Inherits="NutriDiario.PaginaDiario" %>

<asp:Content ID="titulo" ContentPlaceHolderID="cphTitulo" runat="server">Diario — NutriDiario</asp:Content>

<asp:Content ID="cuerpo" ContentPlaceHolderID="cphContenido" runat="server">

    <div class="mb-3">
        <h1 class="h4 mb-0">Diario</h1>
        <p class="texto-suave small mb-0">Historial de los últimos 14 días. Tocá un día para ver el detalle.</p>
    </div>

    <div class="row g-2 mb-3">
        <asp:Repeater ID="rptDias" runat="server">
            <ItemTemplate>
                <div class="col-6 col-md-3 col-lg-2">
                    <a class="card p-2 h-100 text-decoration-none text-reset" href='<%# Eval("Link") %>'>
                        <div class="d-flex justify-content-between align-items-center">
                            <span class="small fw-bold"><%#: Eval("FechaTexto") %></span>
                            <i class="bi bi-chevron-right small texto-suave"></i>
                        </div>
                        <div class="dia <%# Eval("ClaseDia") %> mt-2"><%#: Eval("PorcentajeTexto") %></div>
                        <div class="small texto-suave mt-1"><%#: Eval("DetalleTexto") %></div>
                    </a>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>

    <div class="d-flex gap-3 small texto-suave mb-4">
        <span><span class="dia dia-cumple px-2 py-1">Cumple</span></span>
        <span><span class="dia dia-parcial px-2 py-1">Parcial</span></span>
        <span><span class="dia dia-nocumple px-2 py-1">No cumple</span></span>
    </div>

</asp:Content>
