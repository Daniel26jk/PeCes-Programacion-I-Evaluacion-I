<%@ Page Title="Crear Ticket" Language="C#" MasterPageFile="~/MPSitio.master"
    AutoEventWireup="true" CodeBehind="TicketCrear.aspx.cs" Inherits="PeCes.Web.TicketCrear" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
  <h2>Agregar Ticket</h2>
  <asp:ValidationSummary ID="vsErrores" runat="server" CssClass="text-danger" />

  <table class="table">
    <tr>
      <td><asp:Label runat="server" Text="Tipo de Cliente:" AssociatedControlID="ddlTipoCliente" /></td>
      <td>
        <asp:DropDownList ID="ddlTipoCliente" runat="server" AutoPostBack="true"
          OnSelectedIndexChanged="ddlTipoCliente_SelectedIndexChanged">

          <asp:ListItem Text="Seleccionar" Value="" Disabled="True" Selected="True" />
          <asp:ListItem Text="Persona Natural" Value="PN" />
          <asp:ListItem Text="Empresa" Value="E" />
        </asp:DropDownList>
      </td>
    </tr>
    <tr>
      <td><asp:Label runat="server" Text="Nombre:" AssociatedControlID="txtNombre" /></td>
      <td><asp:TextBox ID="txtNombre" runat="server" /></td>
    </tr>
    <tr>
      <td><asp:Label runat="server" Text="RUT:" AssociatedControlID="txtRut" /></td>
      <td><asp:TextBox ID="txtRut" runat="server" /></td>
    </tr>
    <tr>
      <td><asp:Label runat="server" Text="Teléfono:" AssociatedControlID="txtTelefono" /></td>
      <td><asp:TextBox ID="txtTelefono" runat="server" /></td>
    </tr>
    <tr>
      <td><asp:Label runat="server" Text="Email:" AssociatedControlID="txtEmail" /></td>
      <td><asp:TextBox ID="txtEmail" runat="server" /></td>
    </tr>
    <tr>
      <td><asp:Label runat="server" Text="Razón Social:" AssociatedControlID="txtRazonSocial" /></td>
      <td>
        <asp:TextBox ID="txtRazonSocial" runat="server" Enabled="false" />
      </td>
    </tr>
    <tr>
      <td><asp:Label runat="server" Text="Producto:" AssociatedControlID="txtProducto" /></td>
      <td><asp:TextBox ID="txtProducto" runat="server" /></td>
    </tr>
    <tr>
      <td><asp:Label runat="server" Text="Descripción:" AssociatedControlID="txtDescripcion" /></td>
      <td><asp:TextBox ID="txtDescripcion" runat="server" TextMode="MultiLine" Rows="4" /></td>
    </tr>
    <tr>
      <td><asp:Label runat="server" Text="Estado:" AssociatedControlID="ddlEstado" /></td>
      <td>
        <asp:DropDownList ID="ddlEstado" runat="server">
          <asp:ListItem Text="Seleccionar" Value="" Disabled="True" Selected="True" />
          <asp:ListItem Text="Pendiente" Value="Pendiente" />
          <asp:ListItem Text="En Proceso" Value="En Proceso" />
          <asp:ListItem Text="Terminado" Value="Terminado" />
        </asp:DropDownList>
      </td>
    </tr>
    <tr>
      <td colspan="2">
        <asp:Button ID="btnGuardar" runat="server" Text="Guardar Ticket"
          CssClass="btn btn-primary" OnClick="btnGuardar_Click" />
      </td>
    </tr>
  </table>
</asp:Content>
