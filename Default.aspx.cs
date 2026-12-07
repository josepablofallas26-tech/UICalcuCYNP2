using System;

namespace UICalcu
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object remitente, EventArgs argumentos)
        {
            Response.Redirect("Vistas/Inicio.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
