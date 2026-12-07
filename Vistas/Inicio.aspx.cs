using System;
using System.Threading.Tasks;
using System.Web.UI;
using System.Web.UI.WebControls;
using UICalcu.Servicios;

namespace UICalcu
{
    public partial class Inicio : Page
    {
        private readonly IHistorialConversionServicio servicioHistorial = new HistorialConversionServicio();

        protected void Page_Load(object remitente, EventArgs argumentos)
        {
            if (!IsPostBack)
            {
                RegisterAsyncTask(new PageAsyncTask(CargarHistorialAsync));
            }
        }

        protected async void btnConvertir_Click(object remitente, EventArgs argumentos)
        {
            if (!Page.IsValid)
            {
                return;
            }

            try
            {
                var resultadoConversion = await servicioHistorial.ConvertirAsync(
                    ddlTipoConversion.SelectedValue,
                    txtValorEntrada.Text);

                lblResultado.Text = resultadoConversion.ValorSalida;
                pnlResultado.Visible = true;
                MostrarMensaje("Conversión registrada correctamente.", false);
                await CargarHistorialAsync();
            }
            catch (Exception excepcion)
            {
                pnlResultado.Visible = false;
                MostrarMensaje("No fue posible convertir el valor. " + excepcion.Message, true);
            }
        }

        protected async void gvHistorial_RowCommand(object remitente, GridViewCommandEventArgs argumentos)
        {
            if (argumentos.CommandName != "EliminarHistorial")
            {
                return;
            }

            try
            {
                var idHistorialConversion = Convert.ToInt32(argumentos.CommandArgument);
                await servicioHistorial.EliminarAsync(idHistorialConversion);
                MostrarMensaje("El registro se eliminó correctamente.", false);
                await CargarHistorialAsync();
            }
            catch (Exception excepcion)
            {
                MostrarMensaje("No fue posible eliminar el registro. " + excepcion.Message, true);
            }
        }

        protected async void btnBuscarTipo_Click(object remitente, EventArgs argumentos)
        {
            try
            {
                gvHistorial.DataSource = await servicioHistorial.BuscarPorTipoAsync(txtBuscarTipo.Text);
                gvHistorial.DataBind();
                MostrarMensaje(string.IsNullOrWhiteSpace(txtBuscarTipo.Text) ? "Se muestra el historial completo." : "Búsqueda realizada correctamente.", false);
            }
            catch (Exception excepcion)
            {
                MostrarMensaje("No se pudo buscar el historial. " + excepcion.Message, true);
            }
        }

        private async Task CargarHistorialAsync()
        {
            try
            {
                gvHistorial.DataSource = await servicioHistorial.ObtenerTodosAsync();
                gvHistorial.DataBind();
            }
            catch (Exception excepcion)
            {
                MostrarMensaje("No se pudo cargar el historial. " + excepcion.Message, true);
            }
        }

        private void MostrarMensaje(string mensaje, bool esError)
        {
            lblMensaje.Text = mensaje;
            lblMensaje.CssClass = esError ? "mensaje error" : "mensaje exito";
        }
    }
}
