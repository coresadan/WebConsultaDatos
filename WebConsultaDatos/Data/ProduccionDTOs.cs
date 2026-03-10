namespace WebConsultaDatos.Data
{
    public class ProduccionDiaDTO
    {
        public string Dia { get; set; } = "";
        public int Total { get; set; }
    }

    public class HoraDTO
    {
        public int Hora { get; set; }
        public string HoraStr => $"{Hora}:00h";
        public int Total { get; set; }
    }

    public class SemanaCalidadDTO
    {
        public string NombreDia { get; set; } = "";
        public int CantidadOk { get; set; }
        public int CantidadError { get; set; }
        public int Orden { get; set; }
    }
}