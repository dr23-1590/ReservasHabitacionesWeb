namespace ReservasHabitacionesWeb.Models
{
    public class Habitacion
    {
        public int HabitacionId { get; set; }
        public string Numero { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public int Capacidad { get; set; }
        public decimal PrecioPorNoche { get; set; }
        public string Estado { get; set; } = string.Empty;
    }
}