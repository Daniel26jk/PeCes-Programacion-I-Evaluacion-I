using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using PeCes.Negocio.Controllers;   // ReadAll, Search

namespace PeCes.Web
{
    public partial class TicketListar : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Mensaje desde creación
                var msg = Request.QueryString["msg"];
                if (msg == "ok")
                    lblMensaje.Text = "El ticket fue agregado con éxito";
                else if (msg == "error")
                    lblMensaje.Text = "El ticket no pudo ser agregado";

                BindGrid();
            }
        }

        private void BindGrid()
        {
            var filtro = Request.QueryString["filtro"];
            var lista = string.IsNullOrEmpty(filtro)
                ? TicketController.ReadAll()
                : TicketController.Search(filtro);

            if (lista.Count == 0)
            {
                gvTickets.Visible = false;
                lblVacio.Visible = true;
            }
            else
            {
                gvTickets.Visible = true;
                lblVacio.Visible = false;
                gvTickets.DataSource = lista;
                gvTickets.DataBind();
            }
        }

        protected void gvTickets_VerDetalle(object sender, CommandEventArgs e)
        {
            var id = e.CommandArgument.ToString();
            Response.Redirect($"~/TicketDetalle.aspx?id={id}");
        }
    }
}
