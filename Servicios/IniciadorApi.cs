using System;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace UICalcu.Servicios
{
    /// <summary>Inicia el API local y espera su endpoint de salud antes de usarlo.</summary>
    public static class IniciadorApi
    {
        private static readonly SemaphoreSlim CandadoInicio = new SemaphoreSlim(1, 1);
        private static Process procesoApi;

        public static void IniciarApiEnSegundoPlano()
        {
            Task.Run(async () =>
            {
                try
                {
                    await AsegurarApiDisponibleAsync();
                }
                catch (Exception excepcion)
                {
                    Trace.TraceError("No se pudo iniciar APICalcu automáticamente: " + excepcion);
                }
            });
        }

        public static async Task AsegurarApiDisponibleAsync()
        {
            if (await ApiDisponibleAsync())
            {
                return;
            }

            await CandadoInicio.WaitAsync();
            try
            {
                if (await ApiDisponibleAsync())
                {
                    return;
                }

                IniciarProcesoApiSiEsNecesario();

                for (var intento = 1; intento <= 40; intento++)
                {
                    await Task.Delay(500);
                    if (await ApiDisponibleAsync())
                    {
                        return;
                    }
                }

                throw new InvalidOperationException("APICalcu no respondió en 20 segundos. Revise SQL Server LocalDB y el puerto 5059.");
            }
            finally
            {
                CandadoInicio.Release();
            }
        }

        private static void IniciarProcesoApiSiEsNecesario()
        {
            if (procesoApi != null && !procesoApi.HasExited)
            {
                return;
            }

            var rutaProyectoUi = HttpRuntime.AppDomainAppPath;
            var configuracionPreferida = HttpContext.Current == null || HttpContext.Current.IsDebuggingEnabled ? "Debug" : "Release";
            var rutaApi = ConstruirRutaApi(rutaProyectoUi, configuracionPreferida);

            if (!File.Exists(rutaApi))
            {
                var configuracionAlterna = configuracionPreferida == "Debug" ? "Release" : "Debug";
                rutaApi = ConstruirRutaApi(rutaProyectoUi, configuracionAlterna);
            }

            if (!File.Exists(rutaApi))
            {
                throw new FileNotFoundException("No se encontró APICalcu compilado. Compile la solución antes de iniciar UICalcu.", rutaApi);
            }

            var informacionInicio = new ProcessStartInfo
            {
                FileName = rutaApi,
                WorkingDirectory = Path.GetDirectoryName(rutaApi),
                UseShellExecute = false,
                CreateNoWindow = true
            };

            procesoApi = Process.Start(informacionInicio);
            if (procesoApi == null)
            {
                throw new InvalidOperationException("No se pudo iniciar el proceso APICalcu.");
            }
        }

        private static string ConstruirRutaApi(string rutaProyectoUi, string configuracion)
        {
            return Path.GetFullPath(Path.Combine(
                rutaProyectoUi,
                "..",
                "APICalcu",
                "bin",
                configuracion,
                "net10.0",
                "APICalcu.exe"));
        }

        private static async Task<bool> ApiDisponibleAsync()
        {
            var direccionApi = ConfigurationManager.AppSettings["UrlApi"];
            if (string.IsNullOrWhiteSpace(direccionApi))
            {
                return false;
            }

            try
            {
                using (var cliente = new HttpClient { Timeout = TimeSpan.FromSeconds(2) })
                using (var respuesta = await cliente.GetAsync(new Uri(new Uri(direccionApi), "api/salud")))
                {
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
            catch (UriFormatException)
            {
                return false;
            }
        }
    }
}
