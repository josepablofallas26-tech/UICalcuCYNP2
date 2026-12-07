using System.Collections.Generic;
using System.Threading.Tasks;
using UICalcu.Modelos;

namespace UICalcu.Servicios
{
    /// <summary>Contrato para consumir los endpoints del API de conversiones.</summary>
    public interface IHistorialConversionServicio
    {
        Task<ResultadoConversion> ConvertirAsync(string rutaConversion, string valorEntrada);
        Task<IReadOnlyList<HistorialConversion>> ObtenerTodosAsync();
        Task<HistorialConversion> ObtenerPorIdAsync(int idHistorialConversion);
        Task<HistorialConversion> CrearAsync(HistorialConversion historialConversion);
        Task<HistorialConversion> ActualizarAsync(HistorialConversion historialConversion);
        Task EliminarAsync(int idHistorialConversion);
        Task<IReadOnlyList<HistorialConversion>> BuscarPorTipoAsync(string tipoConversion);
    }
}
