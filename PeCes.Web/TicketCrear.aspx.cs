using System;
using PeCes.Negocio.Models;
using PeCes.Negocio.Controllers;


using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PeCes.Web
{
    public partial class TicketCrear : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtRazonSocial.Enabled = false;
            }
        }

        protected void ddlTipoCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Solo habilita Razón Social si es Empresa
            txtRazonSocial.Enabled = ddlTipoCliente.SelectedValue == "E";
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            // Validar mínimos
            if (ddlTipoCliente.SelectedValue == ""
                || string.IsNullOrWhiteSpace(txtNombre.Text)
                || string.IsNullOrWhiteSpace(txtRut.Text)
                || string.IsNullOrWhiteSpace(txtProducto.Text)
                || ddlEstado.SelectedValue == "")
            {
                vsErrores.HeaderText = "Por favor complete los campos obligatorios.";
                return;
            }

            // Crear modelo negocio
            Cliente cliente;
            if (ddlTipoCliente.SelectedValue == "E")
            {
                cliente = new Empresa { RazonSocial = txtRazonSocial.Text };
            }
            else
            {
                cliente = new PersonaNatural();
            }


            cliente.Id = Guid.NewGuid().ToString();
            cliente.Nombre = txtNombre.Text;
            cliente.Rut = txtRut.Text;
            cliente.Telefono = txtTelefono.Text;
            cliente.Email = txtEmail.Text;

            Ticket ticket = new Ticket
            {
                Id = Guid.NewGuid().ToString(),
                Cliente = cliente,
                Producto = txtProducto.Text,
                Descripcion = txtDescripcion.Text,
                Estado = ddlEstado.SelectedValue
            };

            // Guardar y redirigir
            var msg = TicketController.Create(ticket);
            Response.Redirect($"~/TicketListar.aspx?msg={(msg.Contains("éxito") ? "ok" : "error")}");
        }
    }
}
