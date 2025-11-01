using System;
using System.Web.UI;

namespace PeCes.Web
{
    public partial class Home : Page    // ← debe heredar de Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
         
        }
        protected void btnCrearTicket_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/TicketCrear.aspx");
        }
        protected void btnVer_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/TicketListar.aspx");
        }

    }
}
