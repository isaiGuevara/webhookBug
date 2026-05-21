namespace webhookBug.Models
{
    public class JsonModelo
    {
        public string Vin { get; set; } = string.Empty;
        public string Placa { get; set; } = string.Empty;
        public string Dispositivo { get; set; } = string.Empty;
        public DateTime FechaEnvio { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFinal { get; set; }
        public int EventoId { get; set; }
        public string Evento { get; set; } = string.Empty;
        public string Orden { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
    }
}
