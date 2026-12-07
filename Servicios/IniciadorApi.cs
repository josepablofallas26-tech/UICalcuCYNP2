using System;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;

namespace UICalcu.Servicios
{
    /// <summary>Permite ejecutar la interfaz desde Visual Studio y levantar el API local si aún no existe.</summary>
    public static class IniciadorApi
    {
        private static readonly object Candado = new object();
        private static bool intentoRealizado;

        public static void AsegurarApiIniciada()
        {
            lock (Candado)
            {
                if (intentoRealizado || ApiDisponible())
                {
                    return;
                }

                intentoRealizado = true;
                var rutaProyectoUi = HttpRuntime.AppDomainAppPath;
                var configuracion = HttpContext.Current == null ? "Debug" : HttpContext.Current.IsDebuggingEnabled ? "Debug" : "Release";
                var rutaApi = Path.GetFullPath(Path.Combine(
                    rutaProyectoUi,
                    "..",
                    "APICalcu",
                    "bin",
                    configuracion,
                    "net10.0",
                    "APICalcu.exe"));

                if (!File.Exists(rutaApi))
                {
                    return;
                }

                var informacionInicio = new ProcessStartInfo
                {
                    FileName = rutaApi,
                    WorkingDirectory = Path.GetDirectoryName(rutaApi),
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                Process.Start(informacionInicio);
            }
        }

        private static bool ApiDisponible()
        {
            var direccionApi = ConfigurationManager.AppSettings["UrlApi"];

            if (string.IsNullOrWhiteSpace(direccionApi))
            {
                return false;
            }

            try
            {
                using (var cliente = new HttpClient { Timeout = TimeSpan.FromSeconds(1) })
                {
                    var respuesta = cliente.GetAsync(new Uri(new Uri(direccionApi), "api/salud")).GetAwaiter().GetResult();
                    return respuesta.IsSuccessStatusCode;
                }
            }
            catch (HttpRequestException)
            {
                return false;
            }
            catch (TaskCanceledException)
            {
                return false;
            }
        }
    }
}
