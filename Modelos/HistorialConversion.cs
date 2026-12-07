using System;

namespace UICalcu.Modelos
{
    /// <summary>Representa el modelo recibido y enviado por el API de conversiones.</summary>
    public class HistorialConversion
    {
        public int IdHistorialConversion { get; set; }
        public string TipoConversion { get; set; }
        public string ValorEntrada { get; set; }
        public string ValorSalida { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string UsuarioCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }
        public string UsuarioModificacion { get; set; }
        public DateTime? FechaEliminacion { get; set; }
        public string UsuarioEliminacion { get; set; }
    }
}
