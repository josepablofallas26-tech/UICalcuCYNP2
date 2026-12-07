using System;

namespace UICalcu.Modelos
{
    /// <summary>Contiene la respuesta de una conversión realizada por el API.</summary>
    public class ResultadoConversion
    {
        public string TipoConversion { get; set; }
        public string ValorEntrada { get; set; }
        public string ValorSalida { get; set; }
        public int IdHistorialConversion { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}
