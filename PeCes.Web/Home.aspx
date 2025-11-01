<%@ Page 
    Title="Home" 
    Language="C#" 
    MasterPageFile="~/MPSitio.Master" 
    AutoEventWireup="true"
    CodeBehind="Home.aspx.cs"
    Inherits="PeCes.Web.Home" 
%>
<asp:Content 
    ID="BodyContent" 
    ContentPlaceHolderID="MainContent" 
    runat="server">
  <h1>¡Bienvenido! Ingresa un ticket de soporte para empezar.</h1>
    <asp:Image
  ID="imgLogo"
  runat="server"
  ImageUrl="~/Content/imagen1.png"
  AlternateText="Logo PeCe’s"
  CssClass="logo" />
     <!-- Botón para ir a Crear Ticket -->
  <asp:Button 
    ID="btnCrearTicket" 
    runat="server" 
    CssClass="btn btn-primary mt-3" 
    Text="Crear Ticket" 
    OnClick="btnCrearTicket_Click" />

     <!-- Botón para ir a Listado Tickets -->

  <asp:Button ID="btnVer" runat="server"
   Text ="Ver tickets creados"
   CssClass ="btn btn-secondary"
   OnClick ="btnVer_Click" />

</asp:Content>
