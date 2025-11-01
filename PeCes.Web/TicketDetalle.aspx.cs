using System;
using System.Web.UI;
using PeCes.Negocio.Controllers;
using PeCes.Negocio.Models;

namespace PeCes.Web
{
    public partial class TicketDetalle : Page
    {
        private string _ticketId;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                _ticketId = Request.QueryString["id"];
                if (string.IsNullOrEmpty(_ticketId))
                {
                    lblError.Text = "ID de ticket no especificado.";
                    lblError.Visible = true;
                    DisableAll();
                    return;
                }

                var ticket = TicketController.Read(_ticketId);
                if (ticket == null)
                {
                    lblError.Text = "Ticket no encontrado.";
                    lblError.Visible = true;
                    DisableAll();
                    return;
                }

                // Llenar labels
                lblId.Text = ticket.Id;
                lblCliente.Text = ticket.Cliente.Nombre;
                lblRut.Text = ticket.Cliente.Rut;
                lblRazonSocial.Text = (ticket.Cliente is Empresa emp) ? emp.RazonSocial : "--";
                lblTelefono.Text = ticket.Cliente.Telefono;
                lblEmail.Text = ticket.Cliente.Email;
                lblProducto.Text = ticket.Producto;
                lblDescripcion.Text = ticket.Descripcion;
                lblEstado.Text = ticket.Estado;

                // Guardar en ViewState para postbacks
                ViewState["TicketId"] = ticket.Id;
            }
            else
            {
                _ticketId = ViewState["TicketId"] as string;
            }
        }

        private void DisableAll()
        {
            btnVolver.Enabled = false;
            btnActualizar.Enabled = false;
        }

        protected void btnVolver_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/TicketListar.aspx");
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            Response.Redirect($"~/TicketActualizar.aspx?id={_ticketId}");
        }
    }
}
