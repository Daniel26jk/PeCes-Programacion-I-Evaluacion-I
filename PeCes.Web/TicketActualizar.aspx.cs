using System;
using System.Web.UI;
using PeCes.Negocio.Controllers;
using PeCes.Negocio.Models;

namespace PeCes.Web
{
    public partial class TicketActualizar : Page
    {
        private string TicketId
        {
            get => ViewState["TicketId"] as string;
            set => ViewState["TicketId"] = value;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // 1) Leer ID desde URL
                TicketId = Request.QueryString["id"];
                if (string.IsNullOrEmpty(TicketId))
                {
                    lblResultado.Text = "ID de ticket no especificado.";
                    lblResultado.CssClass = "text-danger";
                    DisableForm();
                    return;
                }

                // 2) Cargar datos
                var ticket = TicketController.Read(TicketId);
                if (ticket == null)
                {
                    lblResultado.Text = "Ticket no encontrado.";
                    lblResultado.CssClass = "text-danger";
                    DisableForm();
                    return;
                }

                // 3) Rellenar controles
                lblId.Text = ticket.Id;
                lblCliente.Text = ticket.Cliente.Nombre;
                lblRut.Text = ticket.Cliente.Rut;
                lblRazonSocial.Text = (ticket.Cliente is Empresa emp)
                                          ? emp.RazonSocial
                                          : "--";
                txtTelefono.Text = ticket.Cliente.Telefono;
                txtEmail.Text = ticket.Cliente.Email;
                txtProducto.Text = ticket.Producto;
                txtDescripcion.Text = ticket.Descripcion;
                lblEstado.Text = ticket.Estado;
            }
        }

        private void DisableForm()
        {
            btnActualizar.Enabled = false;
            btnVolver.Enabled = false;
        }

        protected void btnVolver_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/TicketListar.aspx");
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            // 4) Invocar Update
            var msg = TicketController.Update(
                TicketId,
                txtProducto.Text,
                txtDescripcion.Text,
                lblEstado.Text,
                txtEmail.Text,
                txtTelefono.Text
            );

            lblResultado.Text = msg;
            lblResultado.CssClass = msg.Contains("éxito")
                                    ? "text-success"
                                    : "text-danger";
        }
    }
}
