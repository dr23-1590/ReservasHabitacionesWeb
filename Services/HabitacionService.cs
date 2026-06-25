using ReservasHabitacionesWeb.Models;

namespace ReservasHabitacionesWeb.Services
{
    public class HabitacionService : IHabitacionService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<HabitacionService> _logger;
        private readonly IConfiguration _configuration;

        public HabitacionService(
            HttpClient httpClient,
            ILogger<HabitacionService> logger,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _logger = logger;
            _configuration = configuration;
        }

        public async Task<List<Habitacion>> ObtenerHabitacionesAsync()
        {
            try
            {
                _logger.LogInformation("Consultando habitaciones desde el WebAPI.");

                var habitaciones = await _httpClient.GetFromJsonAsync<List<Habitacion>>("api/Habitaciones");

                return habitaciones ?? new List<Habitacion>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener habitaciones desde el WebAPI.");
                return new List<Habitacion>();
            }
        }
    }
}
