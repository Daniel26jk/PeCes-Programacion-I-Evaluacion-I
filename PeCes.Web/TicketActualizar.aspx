<%@ Page 
    Title="Actualizar Ticket" 
    Language="C#" 
    MasterPageFile="~/MPSitio.master" 
    AutoEventWireup="true" 
    CodeBehind="TicketActualizar.aspx.cs" 
    Inherits="PeCes.Web.TicketActualizar" 
%>
<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
  <h2>Actualizar Ticket</h2>
  <asp:Label ID="lblResultado" runat="server" CssClass="text-success" />

  <table class="table">
    <tr>
      <td><strong>ID:</strong></td>
      <td><asp:Label ID="lblId" runat="server" /></td>
    </tr>
    <tr>
      <td><strong>Cliente:</strong></td>
      <td><asp:Label ID="lblCliente" runat="server" /></td>
    </tr>
    <tr>
      <td><strong>RUT:</strong></td>
      <td><asp:Label ID="lblRut" runat="server" /></td>
    </tr>
    <tr>
      <td><strong>Razón Social:</strong></td>
      <td><asp:Label ID="lblRazonSocial" runat="server" /></td>
    </tr>
    <tr>
      <td><strong>Teléfono:</strong></td>
      <td><asp:TextBox ID="txtTelefono" runat="server" /></td>
    </tr>
    <tr>
      <td><strong>Email:</strong></td>
      <td><asp:TextBox ID="txtEmail" runat="server" /></td>
    </tr>
    <tr>
      <td><strong>Producto:</strong></td>
      <td><asp:TextBox ID="txtProducto" runat="server" /></td>
    </tr>
    <tr>
      <td><strong>Descripción:</strong></td>
      <td><asp:TextBox ID="txtDescripcion" runat="server" TextMode="MultiLine" Rows="4" /></td>
    </tr>
    <tr>
      <td><strong>Estado:</strong></td>
      <td><asp:Label ID="lblEstado" runat="server" /></td>
    </tr>
    <tr>
      <td colspan="2">
        <asp:Button ID="btnVolver" runat="server" Text="Volver" CssClass="btn btn-secondary" OnClick="btnVolver_Click" />
        <asp:Button ID="btnActualizar" runat="server" Text="Guardar Cambios" CssClass="btn btn-primary" OnClick="btnActualizar_Click" />
      </td>
    </tr>
  </table>
</asp:Content>
