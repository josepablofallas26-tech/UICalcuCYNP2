using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using UICalcu.Modelos;

namespace UICalcu.Servicios
{
    /// <summary>Implementa la comunicación asíncrona y reutilizable entre Web Forms y el API.</summary>
    public class HistorialConversionServicio : IHistorialConversionServicio
    {
        private static readonly Lazy<HttpClient> ClienteHttp = new Lazy<HttpClient>(CrearClienteHttp);

        public async Task<ResultadoConversion> ConvertirAsync(string rutaConversion, string valorEntrada)
        {
            var valorCodificado = WebUtility.UrlEncode(valorEntrada.Trim());
            using (var respuesta = await EnviarAsync(() => ClienteHttp.Value.GetAsync("api/conversiones/" + rutaConversion + "/" + valorCodificado)))
            {
                return await DeserializarAsync<ResultadoConversion>(respuesta);
            }
        }

        public async Task<IReadOnlyList<HistorialConversion>> ObtenerTodosAsync()
        {
            using (var respuesta = await EnviarAsync(() => ClienteHttp.Value.GetAsync("api/conversiones/historial")))
            {
                return await DeserializarListaAsync(respuesta);
            }
        }

        public async Task<HistorialConversion> ObtenerPorIdAsync(int idHistorialConversion)
        {
            using (var respuesta = await EnviarAsync(() => ClienteHttp.Value.GetAsync("api/conversiones/historial/" + idHistorialConversion)))
            {
                return await DeserializarAsync<HistorialConversion>(respuesta);
            }
        }

        public async Task<HistorialConversion> CrearAsync(HistorialConversion historialConversion)
        {
            using (var contenido = CrearContenido(historialConversion))
            using (var respuesta = await EnviarAsync(() => ClienteHttp.Value.PostAsync("api/conversiones/historial", contenido)))
            {
                return await DeserializarAsync<HistorialConversion>(respuesta);
            }
        }

        public async Task<HistorialConversion> ActualizarAsync(HistorialConversion historialConversion)
        {
            using (var contenido = CrearContenido(historialConversion))
            using (var respuesta = await EnviarAsync(() => ClienteHttp.Value.PutAsync("api/conversiones/historial/" + historialConversion.IdHistorialConversion, contenido)))
            {
                return await DeserializarAsync<HistorialConversion>(respuesta);
            }
        }

        public async Task EliminarAsync(int idHistorialConversion)
        {
            using (var respuesta = await EnviarAsync(() => ClienteHttp.Value.DeleteAsync("api/conversiones/historial/" + idHistorialConversion)))
            {
            }
        }

        public async Task<IReadOnlyList<HistorialConversion>> BuscarPorTipoAsync(string tipoConversion)
        {
            if (string.IsNullOrWhiteSpace(tipoConversion))
            {
                return await ObtenerTodosAsync();
            }

            var tipoCodificado = WebUtility.UrlEncode(tipoConversion.Trim());
            using (var respuesta = await EnviarAsync(() => ClienteHttp.Value.GetAsync("api/conversiones/historial/tipo/" + tipoCodificado)))
            {
                return await DeserializarListaAsync(respuesta);
            }
        }

        private static HttpClient CrearClienteHttp()
        {
            var direccionApi = ConfigurationManager.AppSettings["UrlApi"];
            if (string.IsNullOrWhiteSpace(direccionApi))
            {
                throw new ConfigurationErrorsException("Debe configurar UrlApi en Web.config.");
            }

            return new HttpClient
            {
                BaseAddress = new Uri(direccionApi),
                Timeout = TimeSpan.FromSeconds(30)
            };
        }

        private static async Task<HttpResponseMessage> EnviarAsync(Func<Task<HttpResponseMessage>> enviarSolicitud)
        {
            await IniciadorApi.AsegurarApiDisponibleAsync();
            HttpResponseMessage respuesta;

            try
            {
                respuesta = await enviarSolicitud();
            }
            catch (HttpRequestException)
            {
                await IniciadorApi.AsegurarApiDisponibleAsync();
                respuesta = await enviarSolicitud();
            }

            if (!respuesta.IsSuccessStatusCode)
            {
                var codigoEstado = (int)respuesta.StatusCode;
                var detalle = await respuesta.Content.ReadAsStringAsync();
                respuesta.Dispose();
                throw new InvalidOperationException("El API respondió con el estado " + codigoEstado + ". " + detalle);
            }

            return respuesta;
        }

        private static StringContent CrearContenido(HistorialConversion historialConversion)
        {
            var contenidoJson = JsonConvert.SerializeObject(historialConversion);
            return new StringContent(contenidoJson, Encoding.UTF8, "application/json");
        }

        private static async Task<T> DeserializarAsync<T>(HttpResponseMessage respuesta)
        {
            var contenidoJson = await respuesta.Content.ReadAsStringAsync();
            var resultado = JsonConvert.DeserializeObject<T>(contenidoJson);
            if (resultado == null)
            {
                throw new InvalidOperationException("El API devolvió una respuesta vacía.");
            }

            return resultado;
        }

        private static async Task<IReadOnlyList<HistorialConversion>> DeserializarListaAsync(HttpResponseMessage respuesta)
        {
            var contenidoJson = await respuesta.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<HistorialConversion>>(contenidoJson) ?? new List<HistorialConversion>();
        }
    }
}
