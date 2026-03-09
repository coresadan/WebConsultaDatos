namespace WebConsultaDatos.Data
    {
        public class Aviso
        {
            public int Id { get; set; }
            public string Titulo { get; set; } = string.Empty;
            public string Mensaje { get; set; } = string.Empty;
            public string Emisor { get; set; } = string.Empty;
            public DateTime? Fecha { get; set; } // El ? es porque en la DB puede ser nulo inicialmente
            public string Prioridad { get; set; } = "Baja";
            public string Categoria { get; set; } = "General";
        }
    }
