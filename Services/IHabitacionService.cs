using ReservasHabitacionesWeb.Models;

namespace ReservasHabitacionesWeb.Services
{
    public interface IHabitacionService
    {
        Task<List<Habitacion>> ObtenerHabitacionesAsync();
    }
}
