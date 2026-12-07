using System;
using System.Threading.Tasks;
using System.Web.UI;
using UICalcu.Modelos;
using UICalcu.Servicios;

namespace UICalcu
{
    public partial class EditarHistorial : Page
    {
        private readonly IHistorialConversionServicio servicioHistorial = new HistorialConversionServicio();

        protected void Page_Load(object remitente, EventArgs argumentos)
        {
            if (!IsPostBack)
            {
                RegisterAsyncTask(new PageAsyncTask(CargarHistorialAsync));
            }
        }

        protected async void btnActualizar_Click(object remitente, EventArgs argumentos)
        {
            if (!Page.IsValid || !int.TryParse(hidIdHistorial.Value, out var idHistorialConversion))
            {
                return;
            }

            try
            {
                var historialConversion = new HistorialConversion
                {
                    IdHistorialConversion = idHistorialConversion,
                    TipoConversion = txtTipo.Text.Trim(),
                    ValorEntrada = txtEntrada.Text.Trim(),
                    ValorSalida = txtSalida.Text.Trim(),
                    UsuarioCreacion = "UsuarioWeb",
                    UsuarioModificacion = "UsuarioWeb"
                };

                await servicioHistorial.ActualizarAsync(historialConversion);
                Response.Redirect("Inicio.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception excepcion)
            {
                lblMensaje.CssClass = "mensaje error";
                lblMensaje.Text = "No fue posible actualizar el registro. " + excepcion.Message;
            }
        }

        private async Task CargarHistorialAsync()
        {
            if (!int.TryParse(Request.QueryString["id"], out var idHistorialConversion))
            {
                Response.Redirect("Inicio.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            try
            {
                var historialConversion = await servicioHistorial.ObtenerPorIdAsync(idHistorialConversion);
                hidIdHistorial.Value = historialConversion.IdHistorialConversion.ToString();
                txtTipo.Text = historialConversion.TipoConversion;
                txtEntrada.Text = historialConversion.ValorEntrada;
                txtSalida.Text = historialConversion.ValorSalida;
            }
            catch (Exception excepcion)
            {
                lblMensaje.CssClass = "mensaje error";
                lblMensaje.Text = "No fue posible cargar el registro. " + excepcion.Message;
            }
        }
    }
}
