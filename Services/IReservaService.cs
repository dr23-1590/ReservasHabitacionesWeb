using ReservasHabitacionesWeb.Models;

namespace ReservasHabitacionesWeb.Services
{
    public interface IReservaService
    {
        Task<List<Reserva>> ObtenerReservasAsync();
    }
}
