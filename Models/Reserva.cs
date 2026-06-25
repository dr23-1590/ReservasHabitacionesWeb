namespace ReservasHabitacionesWeb.Models
{
    public class Reserva
    {
        public int ReservaId { get; set; }
        public string NombreCliente { get; set; } = string.Empty;
        public string TelefonoCliente { get; set; } = string.Empty;
        public DateTime FechaEntrada { get; set; }
        public DateTime FechaSalida { get; set; }
        public int CantidadPersonas { get; set; }
        public string EstadoReserva { get; set; } = string.Empty;
        public int HabitacionId { get; set; }
        public Habitacion? Habitacion { get; set; }
    }
}
