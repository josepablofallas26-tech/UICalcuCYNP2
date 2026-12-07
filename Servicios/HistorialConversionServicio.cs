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
    /// <summary>Implementa la comunicación asíncrona entre Web Forms y el API.</summary>
    public class HistorialConversionServicio : IHistorialConversionServicio
    {
        private readonly HttpClient clienteHttp;

        public HistorialConversionServicio()
        {
            var direccionApi = ConfigurationManager.AppSettings["UrlApi"];

            if (string.IsNullOrWhiteSpace(direccionApi))
            {
                throw new ConfigurationErrorsException("Debe configurar UrlApi en Web.config.");
            }

            clienteHttp = new HttpClient
            {
                BaseAddress = new Uri(direccionApi),
                Timeout = TimeSpan.FromSeconds(20)
            };
        }

        public async Task<ResultadoConversion> ConvertirAsync(string rutaConversion, string valorEntrada)
        {
            var valorCodificado = WebUtility.UrlEncode(valorEntrada.Trim());
            var respuesta = await EnviarAsync(() => clienteHttp.GetAsync("api/conversiones/" + rutaConversion + "/" + valorCodificado));
            return await DeserializarAsync<ResultadoConversion>(respuesta);
        }

        public async Task<IReadOnlyList<HistorialConversion>> ObtenerTodosAsync()
        {
            var respuesta = await EnviarAsync(() => clienteHttp.GetAsync("api/conversiones/historial"));
            return await DeserializarListaAsync(respuesta);
        }

        public async Task<HistorialConversion> ObtenerPorIdAsync(int idHistorialConversion)
        {
            var respuesta = await EnviarAsync(() => clienteHttp.GetAsync("api/conversiones/historial/" + idHistorialConversion));
            return await DeserializarAsync<HistorialConversion>(respuesta);
        }

        public async Task<HistorialConversion> CrearAsync(HistorialConversion historialConversion)
        {
            var contenido = CrearContenido(historialConversion);
            var respuesta = await EnviarAsync(() => clienteHttp.PostAsync("api/conversiones/historial", contenido));
            return await DeserializarAsync<HistorialConversion>(respuesta);
        }

        public async Task<HistorialConversion> ActualizarAsync(HistorialConversion historialConversion)
        {
            var contenido = CrearContenido(historialConversion);
            var respuesta = await EnviarAsync(() => clienteHttp.PutAsync("api/conversiones/historial/" + historialConversion.IdHistorialConversion, contenido));
            return await DeserializarAsync<HistorialConversion>(respuesta);
        }

        public async Task EliminarAsync(int idHistorialConversion)
        {
            await EnviarAsync(() => clienteHttp.DeleteAsync("api/conversiones/historial/" + idHistorialConversion));
        }

        private async Task<HttpResponseMessage> EnviarAsync(Func<Task<HttpResponseMessage>> enviarSolicitud)
        {
            HttpResponseMessage respuesta;

            try
            {
                respuesta = await enviarSolicitud();
            }
            catch (HttpRequestException)
            {
                IniciadorApi.AsegurarApiIniciada();
                await Task.Delay(1500);
                respuesta = await enviarSolicitud();
            }

            if (!respuesta.IsSuccessStatusCode)
            {
                var detalle = await respuesta.Content.ReadAsStringAsync();
                throw new InvalidOperationException("El API respondió con el estado " + (int)respuesta.StatusCode + ". " + detalle);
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
