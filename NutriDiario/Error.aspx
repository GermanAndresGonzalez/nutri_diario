<%@ Page Title="Error — NutriDiario" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Error.aspx.cs" Inherits="NutriDiario.PaginaError" %>

<asp:Content ID="cuerpo" ContentPlaceHolderID="cphContenido" runat="server">
    <div class="card p-4 text-center">
        <div class="mb-3">
            <i class="bi bi-emoji-frown display-4" style="color: var(--nd-tertiary);"></i>
        </div>
        <h1 class="h4 mb-2">Algo no salió como esperábamos</h1>
        <p class="texto-suave mb-4">
            Hubo un problema al procesar tu pedido. Podés volver a intentarlo; si el error sigue,
            probá de nuevo más tarde.
        </p>
        <div class="d-grid gap-2 d-sm-flex justify-content-sm-center">
            <a class="btn btn-primary" href="<%: ResolveUrl("~/Default.aspx") %>"><i class="bi bi-house me-1"></i>Volver a Hoy</a>
            <a class="btn btn-outline-primary" href="<%: ResolveUrl("~/Dieta.aspx") %>"><i class="bi bi-clipboard2-pulse me-1"></i>Ir a mi dieta</a>
        </div>
    </div>
</asp:Content>
