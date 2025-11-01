<%@ Page 
    Title="Listar Tickets" 
    Language="C#" 
    MasterPageFile="~/MPSitio.master" 
    AutoEventWireup="true" 
    CodeBehind="TicketListar.aspx.cs" 
    Inherits="PeCes.Web.TicketListar" 
%>
<asp:Content 
    ID="BodyContent" 
    ContentPlaceHolderID="MainContent" 
    runat="server">
  <h2>Listado de Tickets</h2>

  <asp:Label ID="lblMensaje" runat="server" CssClass="text-success" />

  <asp:GridView ID="gvTickets" runat="server" AutoGenerateColumns="false" CssClass="table">
    <Columns>
      <asp:BoundField DataField="Id" HeaderText="ID" Visible="false" />
      <asp:BoundField DataField="Cliente.Nombre" HeaderText="Cliente" />
      <asp:BoundField DataField="Cliente.Rut" HeaderText="RUT" />
      <asp:BoundField DataField="Producto" HeaderText="Producto" />
      <asp:BoundField DataField="Descripcion" HeaderText="Descripción" />
      <asp:BoundField DataField="Estado" HeaderText="Estado" />
      <asp:TemplateField>
        <ItemTemplate>
          <asp:LinkButton 
            runat="server" 
            Text="Ver detalle" 
            CommandArgument='<%# Eval("Id") %>' 
            OnCommand="gvTickets_VerDetalle" />
        </ItemTemplate>
      </asp:TemplateField>
    </Columns>
  </asp:GridView>

  <asp:Label 
    ID="lblVacio" 
    runat="server" 
    CssClass="text-info" 
    Text="No existen registros disponibles para mostrar." 
    Visible="false" />


</asp:Content>
