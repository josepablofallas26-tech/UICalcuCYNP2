using System;
using System.IO;
using System.Web;
using UICalcu.Servicios;

namespace UICalcu
{
    public class Global : HttpApplication
    {
        protected void Application_Start(object remitente, EventArgs argumentos)
        {
            IniciadorApi.IniciarApiEnSegundoPlano();
        }

        protected void Application_Error(object remitente, EventArgs argumentos)
        {
            var excepcion = Server.GetLastError();
            var rutaRegistro = Path.Combine(Server.MapPath("~/App_Data"), "ErroresUI.log");
            Directory.CreateDirectory(Path.GetDirectoryName(rutaRegistro));
            File.AppendAllText(
                rutaRegistro,
                string.Format("{0:O} | {1}{2}", DateTime.UtcNow, excepcion, Environment.NewLine));
        }
    }
}
