using System;
using System.Threading.Tasks;
using System.Web.UI;
using UICalcu.Modelos;
using UICalcu.Servicios;

namespace UICalcu
{
    public partial class CrearHistorial : Page
    {
        private readonly IHistorialConversionServicio servicioHistorial = new HistorialConversionServicio();

        protected async void btnGuardar_Click(object remitente, EventArgs argumentos)
        {
            if (!Page.IsValid)
            {
                return;
            }

            try
            {
                var historialConversion = new HistorialConversion
                {
                    TipoConversion = txtTipo.Text.Trim(),
                    ValorEntrada = txtEntrada.Text.Trim(),
                    ValorSalida = txtSalida.Text.Trim(),
                    UsuarioCreacion = "UsuarioWeb"
                };

                await servicioHistorial.CrearAsync(historialConversion);
                Response.Redirect("Inicio.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception excepcion)
            {
                lblMensaje.CssClass = "mensaje error";
                lblMensaje.Text = "No fue posible guardar el registro. " + excepcion.Message;
            }
        }
    }
}
