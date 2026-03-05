 namespace WebConsultaDatos.Data;

    public class TrazabilidadDTO
    {
        public int IdHistorial { get; set; }
        public string NombrePieza { get; set; } = "";
        public string NombreColor { get; set; } = "";
        public string NombreOperario { get; set; } = "";
    public string Semana { get; set; } = "";
    public DateTime Fecha { get; set; }
        public string Estado { get; set; } = "";
    }
