using ReservasHabitacionesWeb.Models;

namespace ReservasHabitacionesWeb.Services
{
    public class ReservaService : IReservaService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ReservaService> _logger;
        private readonly IConfiguration _configuration;

        public ReservaService(
            HttpClient httpClient,
            ILogger<ReservaService> logger,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _logger = logger;
            _configuration = configuration;
        }

        public async Task<List<Reserva>> ObtenerReservasAsync()
        {
            try
            {
                _logger.LogInformation("Consultando reservas desde el WebAPI.");

                var reservas = await _httpClient.GetFromJsonAsync<List<Reserva>>("api/Reservas");

                return reservas ?? new List<Reserva>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener reservas desde el WebAPI.");
                return new List<Reserva>();
            }
        }
    }
}