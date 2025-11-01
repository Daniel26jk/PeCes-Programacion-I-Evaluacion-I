<%@ Page 
    Title="Detalle Ticket" 
    Language="C#" 
    MasterPageFile="~/MPSitio.master"
    AutoEventWireup="true"
    CodeBehind="TicketDetalle.aspx.cs"
    Inherits="PeCes.Web.TicketDetalle" 
%>
<asp:Content 
    ID="BodyContent" 
    ContentPlaceHolderID="MainContent" 
    runat="server">

  <h2>Detalle de Ticket</h2>

  <asp:Label ID="lblError" runat="server" CssClass="text-danger" Visible="false" />

  <table class="table">
    <tr><td><strong>ID:</strong></td><td><asp:Label ID="lblId" runat="server" /></td></tr>
    <tr><td><strong>Cliente:</strong></td><td><asp:Label ID="lblCliente" runat="server" /></td></tr>
    <tr><td><strong>RUT:</strong></td><td><asp:Label ID="lblRut" runat="server" /></td></tr>
    <tr><td><strong>Razón Social:</strong></td><td><asp:Label ID="lblRazonSocial" runat="server" /></td></tr>
    <tr><td><strong>Teléfono:</strong></td><td><asp:Label ID="lblTelefono" runat="server" /></td></tr>
    <tr><td><strong>Email:</strong></td><td><asp:Label ID="lblEmail" runat="server" /></td></tr>
    <tr><td><strong>Producto:</strong></td><td><asp:Label ID="lblProducto" runat="server" /></td></tr>
    <tr><td><strong>Descripción:</strong></td><td><asp:Label ID="lblDescripcion" runat="server" /></td></tr>
    <tr><td><strong>Estado:</strong></td><td><asp:Label ID="lblEstado" runat="server" /></td></tr>
  </table>

  <asp:Button ID="btnVolver" runat="server" Text="Volver" CssClass="btn btn-secondary" OnClick="btnVolver_Click" />
  <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" CssClass="btn btn-primary" OnClick="btnActualizar_Click" />

</asp:Content>
